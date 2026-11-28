using System;
using System.Data;
using System.Data.SqlClient;

namespace FarmPOS
{
    /// <summary>
    /// Builds the data behind the two business intelligence reports:
    ///
    ///     Stock report   - which products are running low
    ///     Profit report  - which products make the farm the most money
    ///
    /// M4 order status: the Stock report counts every sale that took stock off
    /// the shelf (Paid and Awaiting payment); the Profit report counts only Paid
    /// sales. Cancelled web orders are in neither.
    ///
    /// Both use the same SaleItem rows, which are written by BOTH the till (Place
    /// Order) and the website checkout. So a sale made in either place shows up in
    /// these reports - that is the M4 consistency requirement.
    ///
    /// The numbers are worked out here in C#, and the same DataTable feeds the
    /// on-screen table, the chart and the Crystal printout, so all three always agree.
    ///
    /// Every query is PARAMETERISED (no user input glued into SQL) - that is the
    /// SQL injection defence.
    /// </summary>
    public static class ReportData
    {
        private static string ConnectionString
        {
            get { return Properties.Settings.Default.ist3bzConnectionString; }
        }

        /// <summary>
        /// For every product: its current stock, and how many were sold (and for how
        /// much) in the chosen date range. Products with no sales still appear, with
        /// zeros, because a product that has stopped selling is worth seeing too.
        /// </summary>
        private const string BaseSql = @"
SELECT  p.ProductID,
        p.ProductName,
        p.Price,
        p.CostPrice,
        p.QuantityOnHand,
        ISNULL(s.UnitsSold, 0) AS UnitsSold,
        ISNULL(s.PaidUnits, 0) AS PaidUnits,
        ISNULL(s.Revenue,   0) AS Revenue
FROM    Product p
LEFT JOIN (
        -- UnitsSold: every sale that took stock off the shelf (Paid + Awaiting payment).
        -- PaidUnits / Revenue: only sales where the money was actually received.
        -- Cancelled web orders count in neither (their stock went back).
        SELECT  si.ProductID,
                SUM(CASE WHEN sa.OrderStatus <> 'Cancelled' THEN si.SaleItemQuantity ELSE 0 END)                    AS UnitsSold,
                SUM(CASE WHEN sa.OrderStatus =  'Paid'      THEN si.SaleItemQuantity ELSE 0 END)                    AS PaidUnits,
                SUM(CASE WHEN sa.OrderStatus =  'Paid'      THEN si.SaleItemQuantity * si.SaleItemPrice ELSE 0 END) AS Revenue
        FROM    SaleItem si
        INNER JOIN Sale sa ON sa.SaleID = si.SaleID
        WHERE   sa.SaleDate >= @FromDate
          AND   sa.SaleDate <  @ToDate
        GROUP BY si.ProductID
) s ON s.ProductID = p.ProductID
ORDER BY p.ProductName;";

        private static DataTable LoadRaw(DateTime fromDate, DateTime toDate)
        {
            DataTable raw = new DataTable("Raw");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(BaseSql, cn))
            {
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                // Up to the START of the next day, so the whole "to" day is included.
                cmd.Parameters.AddWithValue("@ToDate", toDate.Date.AddDays(1));
                cmd.CommandTimeout = 60;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(raw);
                }
            }

            return raw;
        }

        // ================================================================
        //  STOCK REPORT
        // ================================================================

        public static DataTable GetStockMovement(DateTime fromDate, DateTime toDate)
        {
            return ShapeStockMovement(LoadRaw(fromDate, toDate));
        }

        /// <summary>
        /// Columns: Product, On Hand, Sold, Status.
        ///
        /// THE RULE (one sentence to explain it):
        ///     OUT OF STOCK - none left.
        ///     LOW          - fewer left than we sold in the selected period,
        ///                    so if the next period sells like this one, we run out.
        ///     OK           - otherwise.
        ///
        /// Kept separate from the SQL so it can be tested with known numbers.
        /// </summary>
        public static DataTable ShapeStockMovement(DataTable raw)
        {
            DataTable t = new DataTable("StockMovement");
            t.Columns.Add("ProductID", typeof(int));
            t.Columns.Add("ProductName", typeof(string));
            t.Columns.Add("QuantityOnHand", typeof(int));
            t.Columns.Add("UnitsSold", typeof(int));
            t.Columns.Add("Status", typeof(string));

            foreach (DataRow r in raw.Rows)
            {
                int onHand = ToInt(r["QuantityOnHand"]);
                int sold = ToInt(r["UnitsSold"]);

                string status;
                if (onHand <= 0) status = "OUT OF STOCK";
                else if (onHand < sold) status = "LOW";
                else status = "OK";

                t.Rows.Add(ToInt(r["ProductID"]), Convert.ToString(r["ProductName"]), onHand, sold, status);
            }

            return t;
        }

        // ================================================================
        //  PROFIT REPORT
        // ================================================================

        public static DataTable GetMarginByProduct(DateTime fromDate, DateTime toDate)
        {
            return ShapeMarginByProduct(LoadRaw(fromDate, toDate));
        }

        /// <summary>
        /// Columns: Product, Cost, Price, Sold, Revenue, Profit. Most profitable first.
        ///
        ///     Revenue = what customers actually paid
        ///     Profit  = Revenue - (Cost x Sold)
        ///
        /// Revenue comes from the prices actually charged at the time of each sale,
        /// not today's price. Prices can now be changed from the website, so this
        /// keeps old sales honest. If the price never changed, Profit is simply
        /// (Price - Cost) x Sold.
        /// </summary>
        public static DataTable ShapeMarginByProduct(DataTable raw)
        {
            DataTable t = new DataTable("MarginByProduct");
            t.Columns.Add("ProductID", typeof(int));
            t.Columns.Add("ProductName", typeof(string));
            t.Columns.Add("CostPrice", typeof(decimal));
            t.Columns.Add("Price", typeof(decimal));
            t.Columns.Add("UnitsSold", typeof(int));
            t.Columns.Add("Revenue", typeof(decimal));
            t.Columns.Add("Profit", typeof(decimal));

            foreach (DataRow r in raw.Rows)
            {
                decimal cost = ToDecimal(r["CostPrice"]);
                // Profit counts only PAID sales: a web order awaiting payment is not
                // money in the bank yet. (PaidUnits is absent in the offline tests.)
                int sold = ToInt(raw.Columns.Contains("PaidUnits") ? r["PaidUnits"] : r["UnitsSold"]);
                decimal revenue = ToDecimal(r["Revenue"]);
                decimal profit = Math.Round(revenue - cost * sold, 2);

                t.Rows.Add(ToInt(r["ProductID"]), Convert.ToString(r["ProductName"]),
                           cost, ToDecimal(r["Price"]), sold, revenue, profit);
            }

            // Most profitable first.
            t.DefaultView.Sort = "Profit DESC, ProductName ASC";
            DataTable sorted = t.DefaultView.ToTable();
            sorted.TableName = "MarginByProduct";
            return sorted;
        }

        // ================================================================
        //  M3 REPORTS (Product Report, Customer Sales Report)
        // ================================================================

        /// <summary>
        /// The two M3 Crystal reports load the whole Sale (and SaleItem) table. Since
        /// M4, web orders can be "Awaiting payment" or "Cancelled", which are not
        /// completed sales. This removes them from the loaded tables, so those reports
        /// show only PAID sales - without changing the reports themselves.
        /// </summary>
        public static void KeepOnlyPaidSales(DataTable sale, DataTable saleItem)
        {
            var notPaid = new System.Collections.Generic.HashSet<int>();
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT SaleID FROM Sale WHERE OrderStatus <> 'Paid'", cn))
            {
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) notPaid.Add(r.GetInt32(0));
            }
            if (notPaid.Count == 0) return;

            // Lines first, then headers (the dataset may link them).
            foreach (DataTable t in new[] { saleItem, sale })
            {
                if (t == null || !t.Columns.Contains("SaleID")) continue;
                for (int i = t.Rows.Count - 1; i >= 0; i--)
                {
                    object id = t.Rows[i]["SaleID"];
                    if (id != DBNull.Value && notPaid.Contains(Convert.ToInt32(id)))
                        t.Rows.RemoveAt(i);
                }
                t.AcceptChanges();
            }
        }

        // ----------------------------------------------------------------
        //  DBNull-safe conversions.
        // ----------------------------------------------------------------

        private static int ToInt(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        private static decimal ToDecimal(object value)
        {
            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }
    }
}
