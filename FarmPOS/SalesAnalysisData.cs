using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace FarmPOS
{
    /// <summary>
    /// M4 (lecturer feedback): the data behind the five Sales Analysis graphs.
    ///
    ///   1. Website vs till sales over time
    ///   2. Revenue and profit per month
    ///   3. How customers pay (Cash / Card / EFT)
    ///   4. Top 5 customers by spend
    ///   5. Busiest days of the week
    ///
    /// Rules (the same as the Profit report, and the same SQL as the website's
    /// Admin > Reports page, so both systems always show identical figures):
    ///   - Money counts only PAID sales. A web order awaiting payment is not money
    ///     received yet; a cancelled order never counts.
    ///   - Profit = (price sold at - current cost price) x quantity.
    ///   - A sale is a "website" sale when it was recorded under the Online Store
    ///     staff record (Staff.Role = 'Online'); everything else is the farm till.
    ///   - Every query is parameterised.
    /// </summary>
    public static class SalesAnalysisData
    {
        private static string ConnectionString
        {
            get { return Properties.Settings.Default.ist3bzConnectionString; }
        }

        public const string Website = "Website";
        public const string Till = "Farm till";

        // ---------------------------------------------------------------
        //  SQL (copied word for word into the website's ReportService.cs)
        // ---------------------------------------------------------------

        /// <summary>Paid revenue per day and channel.</summary>
        private const string ChannelSql = @"
SELECT  CAST(s.SaleDate AS DATE)                                           AS SaleDay,
        CASE WHEN st.Role = 'Online' THEN 1 ELSE 0 END                     AS IsWeb,
        SUM(si.SaleItemQuantity * si.SaleItemPrice)                        AS Revenue
FROM    Sale s
JOIN    SaleItem si ON si.SaleID  = s.SaleID
LEFT JOIN Staff  st ON st.StaffID = s.StaffID
WHERE   s.OrderStatus = 'Paid' AND s.SaleDate >= @from AND s.SaleDate < @to
GROUP BY CAST(s.SaleDate AS DATE), CASE WHEN st.Role = 'Online' THEN 1 ELSE 0 END;";

        /// <summary>Paid revenue and profit per calendar month.</summary>
        private const string MonthlySql = @"
SELECT  YEAR(s.SaleDate)                                                   AS Y,
        MONTH(s.SaleDate)                                                  AS M,
        SUM(si.SaleItemQuantity * si.SaleItemPrice)                        AS Revenue,
        SUM(si.SaleItemQuantity * (si.SaleItemPrice - ISNULL(p.CostPrice, 0))) AS Profit
FROM    Sale s
JOIN    SaleItem si ON si.SaleID   = s.SaleID
LEFT JOIN Product p ON p.ProductID = si.ProductID
WHERE   s.OrderStatus = 'Paid' AND s.SaleDate >= @from AND s.SaleDate < @to
GROUP BY YEAR(s.SaleDate), MONTH(s.SaleDate)
ORDER BY Y, M;";

        /// <summary>Paid revenue per payment method (as recorded).</summary>
        private const string PaymentSql = @"
SELECT  ISNULL(s.PaymentOption, '')                                        AS PaymentOption,
        SUM(si.SaleItemQuantity * si.SaleItemPrice)                        AS Revenue
FROM    Sale s
JOIN    SaleItem si ON si.SaleID = s.SaleID
WHERE   s.OrderStatus = 'Paid' AND s.SaleDate >= @from AND s.SaleDate < @to
GROUP BY ISNULL(s.PaymentOption, '');";

        /// <summary>The five customers who spent the most (paid).</summary>
        private const string TopCustomersSql = @"
SELECT TOP 5
        LTRIM(RTRIM(ISNULL(c.FName, '') + ' ' + ISNULL(c.LName, '')))      AS Customer,
        SUM(si.SaleItemQuantity * si.SaleItemPrice)                        AS Spent
FROM    Sale s
JOIN    SaleItem si ON si.SaleID     = s.SaleID
JOIN    Customer c  ON c.CustomerID  = s.CustomerID
WHERE   s.OrderStatus = 'Paid' AND s.SaleDate >= @from AND s.SaleDate < @to
GROUP BY c.CustomerID, c.FName, c.LName
ORDER BY Spent DESC;";

        /// <summary>
        /// Number of orders per weekday (0 = Monday ... 6 = Sunday; 1 Jan 1900 was a
        /// Monday, so this does not depend on the server's language settings).
        /// One order = one web order reference, or one customer's till sale at one
        /// minute (the till writes one Sale row per product line). Cancelled orders
        /// are left out.
        /// </summary>
        private const string WeekdaySql = @"
SELECT  DATEDIFF(DAY, '19000101', s.SaleDate) % 7                         AS DayNo,
        COUNT(DISTINCT ISNULL(s.OrderRef,
              CAST(s.CustomerID AS VARCHAR(10)) + '|' + CONVERT(VARCHAR(16), s.SaleDate, 120))) AS Orders
FROM    Sale s
WHERE   s.OrderStatus <> 'Cancelled' AND s.SaleDate >= @from AND s.SaleDate < @to
GROUP BY DATEDIFF(DAY, '19000101', s.SaleDate) % 7;";

        // ---------------------------------------------------------------
        //  Loading
        // ---------------------------------------------------------------

        private static DataTable Query(string sql, DateTime from, DateTime to)
        {
            DataTable t = new DataTable();
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to", to.Date.AddDays(1));   // whole "to" day included
                cmd.CommandTimeout = 60;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(t);
            }
            return t;
        }

        private static decimal Dec(object o) { return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o); }

        /// <summary>
        /// Graph 1. Columns: Period (string), PeriodStart (DateTime), Website, Till.
        /// Periods of a week (Monday start); for 31 days or less, days instead, so
        /// a short range still shows a proper line. Empty periods are included as 0.
        /// </summary>
        public static DataTable WebsiteVsTill(DateTime from, DateTime to)
        {
            DataTable raw = Query(ChannelSql, from, to);
            bool daily = (to.Date - from.Date).TotalDays <= 31;

            DataTable t = new DataTable("Channel");
            t.Columns.Add("Period", typeof(string));
            t.Columns.Add("PeriodStart", typeof(DateTime));
            t.Columns.Add(Website, typeof(decimal));
            t.Columns.Add(Till, typeof(decimal));

            var rows = new SortedDictionary<DateTime, DataRow>();
            for (DateTime d = Bucket(from.Date, daily); d <= to.Date; d = d.AddDays(daily ? 1 : 7))
            {
                DataRow r = t.NewRow();
                r["Period"] = daily ? d.ToString("dd MMM", ReportChart.ZA) : "w/c " + d.ToString("dd MMM", ReportChart.ZA);
                r["PeriodStart"] = d;
                r[Website] = 0m;
                r[Till] = 0m;
                rows[d] = r;
            }
            foreach (DataRow x in raw.Rows)
            {
                DateTime key = Bucket(Convert.ToDateTime(x["SaleDay"]), daily);
                DataRow r;
                if (!rows.TryGetValue(key, out r)) continue;
                string col = Convert.ToInt32(x["IsWeb"]) == 1 ? Website : Till;
                r[col] = (decimal)r[col] + Dec(x["Revenue"]);
            }
            foreach (DataRow r in rows.Values) t.Rows.Add(r);
            return t;
        }

        /// <summary>Start of the day, or the Monday of its week.</summary>
        public static DateTime Bucket(DateTime d, bool daily)
        {
            d = d.Date;
            if (daily) return d;
            int back = ((int)d.DayOfWeek + 6) % 7;      // Monday = 0
            return d.AddDays(-back);
        }

        /// <summary>Graph 2. Columns: Month (e.g. "Jun 2026"), Revenue, Profit. Months with no sales show 0.</summary>
        public static DataTable MonthlyRevenueProfit(DateTime from, DateTime to)
        {
            DataTable raw = Query(MonthlySql, from, to);
            DataTable t = new DataTable("Monthly");
            t.Columns.Add("Month", typeof(string));
            t.Columns.Add("Revenue", typeof(decimal));
            t.Columns.Add("Profit", typeof(decimal));

            var byMonth = new Dictionary<int, DataRow>();
            for (DateTime m = new DateTime(from.Year, from.Month, 1); m <= to.Date; m = m.AddMonths(1))
            {
                DataRow r = t.NewRow();
                r["Month"] = m.ToString("MMM yyyy", ReportChart.ZA);
                r["Revenue"] = 0m;
                r["Profit"] = 0m;
                t.Rows.Add(r);
                byMonth[m.Year * 100 + m.Month] = r;
            }
            foreach (DataRow x in raw.Rows)
            {
                DataRow r;
                if (byMonth.TryGetValue(Convert.ToInt32(x["Y"]) * 100 + Convert.ToInt32(x["M"]), out r))
                {
                    r["Revenue"] = Math.Round(Dec(x["Revenue"]), 2);
                    r["Profit"] = Math.Round(Dec(x["Profit"]), 2);
                }
            }
            return t;
        }

        /// <summary>Graph 3. Columns: Method (Cash / Card / EFT / Other), Revenue. Largest first.</summary>
        public static DataTable PaymentMethods(DateTime from, DateTime to)
        {
            DataTable raw = Query(PaymentSql, from, to);
            var totals = new Dictionary<string, decimal>();
            foreach (DataRow x in raw.Rows)
            {
                string m = PaymentGroup(Convert.ToString(x["PaymentOption"]));
                decimal v;
                totals.TryGetValue(m, out v);
                totals[m] = v + Dec(x["Revenue"]);
            }
            DataTable t = new DataTable("Payment");
            t.Columns.Add("Method", typeof(string));
            t.Columns.Add("Revenue", typeof(decimal));
            foreach (var kv in totals) if (kv.Value > 0) t.Rows.Add(kv.Key, Math.Round(kv.Value, 2));
            t.DefaultView.Sort = "Revenue DESC";
            return t.DefaultView.ToTable();
        }

        /// <summary>Till says "Cash"/"Card"; the website says "Cash"/"EFT". Anything else is "Other".</summary>
        public static string PaymentGroup(string option)
        {
            string o = (option ?? "").Trim().ToLowerInvariant();
            if (o.Contains("cash")) return "Cash";
            if (o.Contains("card")) return "Card";
            if (o.Contains("eft") || o.Contains("bank") || o.Contains("transfer")) return "EFT";
            return "Other";
        }

        /// <summary>Graph 4. Columns: Customer, Spent. Biggest spender first.</summary>
        public static DataTable TopCustomers(DateTime from, DateTime to)
        {
            DataTable raw = Query(TopCustomersSql, from, to);
            DataTable t = new DataTable("TopCustomers");
            t.Columns.Add("Customer", typeof(string));
            t.Columns.Add("Spent", typeof(decimal));
            foreach (DataRow x in raw.Rows)
            {
                string name = Convert.ToString(x["Customer"]);
                if (name.Length == 0) name = "(no name)";
                t.Rows.Add(name, Math.Round(Dec(x["Spent"]), 2));
            }
            return t;
        }

        public static readonly string[] DayNames = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        /// <summary>Graph 5. Columns: Day (Mon..Sun, always all seven), Orders.</summary>
        public static DataTable BusiestDays(DateTime from, DateTime to)
        {
            DataTable raw = Query(WeekdaySql, from, to);
            int[] counts = new int[7];
            foreach (DataRow x in raw.Rows)
            {
                int d = Convert.ToInt32(x["DayNo"]);
                if (d >= 0 && d < 7) counts[d] = Convert.ToInt32(x["Orders"]);
            }
            DataTable t = new DataTable("Weekdays");
            t.Columns.Add("Day", typeof(string));
            t.Columns.Add("Orders", typeof(int));
            for (int i = 0; i < 7; i++) t.Rows.Add(DayNames[i], counts[i]);
            return t;
        }
    }
}
