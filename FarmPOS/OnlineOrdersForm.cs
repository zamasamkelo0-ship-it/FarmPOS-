using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// M4 (mentor feedback): ONLINE ORDERS - PAY ON COLLECTION.
    ///
    /// A website order is saved as "Awaiting payment": the stock is reserved,
    /// but the sale is not complete until the customer pays. The customer comes
    /// to the farm with the order reference from the website (e.g. RS-3023).
    /// Staff find the order here, take payment and click Confirm - the order
    /// becomes "Paid", and only then does it count as revenue in the Profit
    /// report. If the customer never comes, staff Cancel the order and the
    /// stock goes back on the shelf.
    ///
    /// One web order = several Sale rows (one per product) sharing one OrderRef.
    /// Every change is a single checked SQL statement or one transaction, so two
    /// staff members can never confirm or cancel the same order twice.
    /// </summary>
    public partial class OnlineOrdersForm : BaseForm
    {
        private const string Awaiting = "Awaiting payment";
        private const string Paid = "Paid";
        private const string Cancelled = "Cancelled";

        private static readonly CultureInfo ZA = CultureInfo.GetCultureInfo("en-ZA");

        private static string ConnectionString
        {
            get { return Properties.Settings.Default.ist3bzConnectionString; }
        }

        public OnlineOrdersForm()
        {
            InitializeComponent();
        }

        private void OnlineOrdersForm_Load(object sender, EventArgs e)
        {
            ShowNoSelection();
            cboStatus.SelectedIndex = 0;      // "Awaiting payment" - the orders that need action (this loads the list)
        }

        // ================================================================
        //  LIST OF ORDERS
        // ================================================================

        private void LoadOrders()
        {
            string selectedRef = SelectedRef();
            try
            {
                DataTable t = new DataTable();
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT  s.OrderRef                                                         AS [Order Ref],
        MIN(s.SaleDate)                                                    AS [Ordered],
        LTRIM(RTRIM(ISNULL(c.FName, '') + ' ' + ISNULL(c.LName, '')))      AS [Customer],
        c.ContactNumber                                                    AS [Phone],
        COUNT(*)                                                           AS [Items],
        SUM(s.TotalAmount)                                                 AS [Total],
        MAX(s.PaymentOption)                                               AS [Payment],
        MAX(s.DeliveryOption)                                              AS [Collection],
        MAX(s.OrderStatus)                                                 AS [Status],
        MAX(cs.StaffName)                                                  AS [Confirmed By],
        MAX(s.ConfirmedDate)                                               AS [Confirmed On]
FROM    Sale s
LEFT JOIN Customer c  ON c.CustomerID = s.CustomerID
LEFT JOIN Staff    cs ON cs.StaffID   = s.ConfirmedByStaffID
WHERE   s.OrderRef IS NOT NULL
  AND  (@status = 'All' OR s.OrderStatus = @status)
  AND  (@term = '' OR s.OrderRef LIKE '%' + @term + '%'
                   OR c.FName    LIKE '%' + @term + '%'
                   OR c.LName    LIKE '%' + @term + '%')
GROUP BY s.OrderRef, c.FName, c.LName, c.ContactNumber
ORDER BY MIN(s.SaleDate) DESC;", cn))
                {
                    cmd.Parameters.AddWithValue("@status", Convert.ToString(cboStatus.SelectedItem ?? "All"));
                    cmd.Parameters.AddWithValue("@term", txtSearch.Text.Trim());
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(t);
                }

                dgvOrders.DataSource = t;
                dgvOrders.Columns["Total"].DefaultCellStyle.Format = "C2";
                dgvOrders.Columns["Total"].DefaultCellStyle.FormatProvider = ZA;
                dgvOrders.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvOrders.Columns["Ordered"].DefaultCellStyle.Format = "dd MMM yyyy HH:mm";
                dgvOrders.Columns["Confirmed On"].DefaultCellStyle.Format = "dd MMM yyyy HH:mm";

                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    string status = Convert.ToString(row.Cells["Status"].Value);
                    row.DefaultCellStyle.BackColor =
                        status == Awaiting ? Color.FromArgb(255, 243, 205) :     // amber - needs action
                        status == Cancelled ? Color.Gainsboro :                   // grey
                        Color.FromArgb(220, 240, 220);                            // green - paid
                }

                // Keep the same order selected after a refresh, if it is still listed.
                dgvOrders.ClearSelection();
                ShowNoSelection();
                if (selectedRef != null)
                {
                    foreach (DataGridViewRow row in dgvOrders.Rows)
                        if (Convert.ToString(row.Cells["Order Ref"].Value) == selectedRef)
                        {
                            row.Selected = true;
                            dgvOrders.CurrentCell = row.Cells[0];
                            break;
                        }
                }

                if (t.Rows.Count == 0 && txtSearch.Text.Trim().Length > 0)
                    lblOrderInfo.Text = "No " + Convert.ToString(cboStatus.SelectedItem).ToLower() +
                                        " orders match '" + txtSearch.Text.Trim() + "'. Check the reference on the customer's slip, or choose 'All'.";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The online orders could not be loaded from the database.\r\n\r\n" +
                                "If this says 'Invalid column name OrderStatus', run _SETUP\\04_M4_Online_Order_Status.sql once.\r\n\r\n" +
                                "Detail: " + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SelectedRef()
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.SelectedRows.Count == 0) return null;
            return Convert.ToString(dgvOrders.CurrentRow.Cells["Order Ref"].Value);
        }

        private string SelectedStatus()
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.SelectedRows.Count == 0) return null;
            return Convert.ToString(dgvOrders.CurrentRow.Cells["Status"].Value);
        }

        private void btnSearch_Click(object sender, EventArgs e) { LoadOrders(); }
        private void btnRefresh_Click(object sender, EventArgs e) { LoadOrders(); }
        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e) { LoadOrders(); }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadOrders();
            }
        }

        // ================================================================
        //  SELECTED ORDER
        // ================================================================

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            string orderRef = SelectedRef();
            if (orderRef == null) { ShowNoSelection(); return; }

            DataGridViewRow r = dgvOrders.CurrentRow;
            string status = SelectedStatus();
            decimal total = Convert.ToDecimal(r.Cells["Total"].Value);

            string info = string.Format(ZA, "{0}  |  {1}  |  Total {2:C2}  |  Customer chose: {3}, {4}  |  Status: {5}",
                orderRef, r.Cells["Customer"].Value, total, r.Cells["Payment"].Value, r.Cells["Collection"].Value, status);
            if (status != Awaiting && r.Cells["Confirmed By"].Value != DBNull.Value)
                info += string.Format("\r\n{0} by {1} on {2:dd MMM yyyy HH:mm}",
                    status == Paid ? "Payment confirmed" : "Cancelled", r.Cells["Confirmed By"].Value, r.Cells["Confirmed On"].Value);
            lblOrderInfo.Text = info;

            LoadItems(orderRef);

            bool canAct = status == Awaiting;
            btnConfirm.Enabled = canAct;
            btnCancelOrder.Enabled = canAct;
            btnPrintReceipt.Enabled = status == Paid;     // receipts only for completed (paid) orders
            cboPayment.Enabled = canAct;

            // Pre-select what the customer said they would pay with.
            string chosen = Convert.ToString(r.Cells["Payment"].Value);
            cboPayment.SelectedIndex = chosen == "EFT" ? 2 : chosen == "Card" ? 1 : 0;
        }

        private void LoadItems(string orderRef)
        {
            try
            {
                DataTable t = new DataTable();
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT  s.SaleID                                AS [Sale ID],
        ISNULL(p.ProductName, s.ProductName)    AS [Product],
        si.SaleItemQuantity                     AS [Qty],
        si.SaleItemPrice                        AS [Unit Price],
        s.TotalAmount                           AS [Line Total]
FROM    Sale s
LEFT JOIN SaleItem si ON si.SaleID = s.SaleID
LEFT JOIN Product  p  ON p.ProductID = si.ProductID
WHERE   s.OrderRef = @ref
ORDER BY s.SaleID;", cn))
                {
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(t);
                }

                dgvItems.DataSource = t;
                foreach (string col in new[] { "Unit Price", "Line Total" })
                {
                    dgvItems.Columns[col].DefaultCellStyle.Format = "C2";
                    dgvItems.Columns[col].DefaultCellStyle.FormatProvider = ZA;
                    dgvItems.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The order items could not be loaded.\r\n\r\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowNoSelection()
        {
            lblOrderInfo.Text = "Select an order above to see its items.";
            dgvItems.DataSource = null;
            btnConfirm.Enabled = false;
            btnCancelOrder.Enabled = false;
            btnPrintReceipt.Enabled = false;
            cboPayment.Enabled = false;
        }

        // ================================================================
        //  CONFIRM PAYMENT & COLLECTION
        // ================================================================

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string orderRef = SelectedRef();
            if (orderRef == null || SelectedStatus() != Awaiting) return;

            if (Session.StaffID == 0)
            {
                MessageBox.Show("Staff login not detected. Please log in again.", "Missing Staff",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboPayment.SelectedItem == null)
            {
                MessageBox.Show("Choose how the customer paid (Cash, Card or EFT).", "Payment method",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string payment = cboPayment.SelectedItem.ToString();
            decimal total = Convert.ToDecimal(dgvOrders.CurrentRow.Cells["Total"].Value);
            string customer = Convert.ToString(dgvOrders.CurrentRow.Cells["Customer"].Value);

            if (MessageBox.Show(string.Format(ZA, "Confirm that {0} has paid {1:C2} by {2} for order {3}?", customer, total, payment, orderRef),
                                "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int rows;
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE Sale
   SET OrderStatus = 'Paid', PaymentOption = @pay,
       ConfirmedByStaffID = @staff, ConfirmedDate = GETDATE()
 WHERE OrderRef = @ref AND OrderStatus = 'Awaiting payment';", cn))
                {
                    cmd.Parameters.AddWithValue("@pay", payment);
                    cmd.Parameters.AddWithValue("@staff", Session.StaffID);
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    cn.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                if (rows == 0)
                    MessageBox.Show("This order was already confirmed or cancelled (perhaps on another computer). The list has been refreshed.",
                                    "Already processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    MessageBox.Show(string.Format(ZA,
                        "Payment confirmed for {0}: {1:C2} by {2}.\r\n\r\nThe order is now Paid. It counts as revenue in the Profit report, and the customer sees 'Paid' under My Orders on the website.\r\n\r\nThe receipt opens next - print it and give it to the customer.",
                        orderRef, total, payment), "Order completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // M4 (lecturer feedback): the customer gets a receipt when the online order is completed.
                    ShowReceipt(orderRef);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The payment could not be saved, so nothing was changed.\r\n\r\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadOrders();
        }

        // ================================================================
        //  CANCEL ORDER (customer never collected)
        // ================================================================

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            string orderRef = SelectedRef();
            if (orderRef == null || SelectedStatus() != Awaiting) return;

            if (Session.StaffID == 0)
            {
                MessageBox.Show("Staff login not detected. Please log in again.", "Missing Staff",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Cancel order " + orderRef + "?\r\n\r\nThe reserved stock will be put back on the shelf, " +
                                "and the order will show as Cancelled on the website.",
                                "Cancel order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            SqlConnection cn = null;
            SqlTransaction tx = null;
            try
            {
                cn = new SqlConnection(ConnectionString);
                cn.Open();
                tx = cn.BeginTransaction();

                // 1. Lock the order's rows and make sure it is still awaiting payment,
                //    so two people can never cancel (and restock) the same order twice.
                int waiting;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Sale WITH (UPDLOCK, HOLDLOCK) WHERE OrderRef = @ref AND OrderStatus = 'Awaiting payment'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    waiting = (int)cmd.ExecuteScalar();
                }
                if (waiting == 0)
                {
                    tx.Rollback(); tx = null;
                    MessageBox.Show("This order was already confirmed or cancelled. The list has been refreshed.",
                                    "Already processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    return;
                }

                // 2. Put the stock back.
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE p
   SET p.QuantityOnHand = p.QuantityOnHand + x.Qty
  FROM Product p
  JOIN (SELECT si.ProductID, SUM(si.SaleItemQuantity) AS Qty
          FROM SaleItem si JOIN Sale s ON s.SaleID = si.SaleID
         WHERE s.OrderRef = @ref AND s.OrderStatus = 'Awaiting payment'
         GROUP BY si.ProductID) x ON x.ProductID = p.ProductID;", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    cmd.ExecuteNonQuery();
                }

                // 3. Mark the order cancelled.
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE Sale
   SET OrderStatus = 'Cancelled', ConfirmedByStaffID = @staff, ConfirmedDate = GETDATE()
 WHERE OrderRef = @ref AND OrderStatus = 'Awaiting payment';", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@staff", Session.StaffID);
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit(); tx = null;
                MessageBox.Show("Order " + orderRef + " cancelled. The stock is back on the shelf, so the till and the website can sell it again.",
                                "Order cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                try { if (tx != null) tx.Rollback(); } catch { }
                MessageBox.Show("The order could not be cancelled, so nothing was changed.\r\n\r\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cn != null) cn.Dispose();
            }

            LoadOrders();
        }

        // ================================================================
        //  RECEIPT (lecturer feedback, M4)
        // ================================================================

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            string orderRef = SelectedRef();
            if (orderRef == null || SelectedStatus() != Paid) return;
            ShowReceipt(orderRef);
        }

        /// <summary>
        /// Opens a print preview of the till slip for a PAID online order - the same
        /// slip style as the Place Order receipt. Everything on it is read back from
        /// the database (not from the screen), so the slip always shows exactly what
        /// was recorded: items, prices, how it was paid, who took payment and when.
        /// </summary>
        private void ShowReceipt(string orderRef)
        {
            DataTable lines = new DataTable();
            try
            {
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT  ISNULL(p.ProductName, s.ProductName)                                   AS ProductName,
        ISNULL(si.SaleItemQuantity, 1)                                         AS Qty,
        ISNULL(si.SaleItemPrice, s.TotalAmount)                                AS UnitPrice,
        s.TotalAmount                                                          AS LineTotal,
        s.SaleDate, s.PaymentOption, s.DeliveryOption, s.OrderStatus, s.ConfirmedDate,
        LTRIM(RTRIM(ISNULL(c.FName, '') + ' ' + ISNULL(c.LName, '')))          AS Customer,
        c.ContactNumber,
        ISNULL(cs.StaffName, '')                                               AS ConfirmedBy
FROM    Sale s
LEFT JOIN SaleItem si ON si.SaleID     = s.SaleID
LEFT JOIN Product  p  ON p.ProductID   = si.ProductID
LEFT JOIN Customer c  ON c.CustomerID  = s.CustomerID
LEFT JOIN Staff    cs ON cs.StaffID    = s.ConfirmedByStaffID
WHERE   s.OrderRef = @ref
ORDER BY s.SaleID;", cn))
                {
                    cmd.Parameters.AddWithValue("@ref", orderRef);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(lines);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The receipt could not be loaded from the database.\r\n\r\n" + ex.Message,
                                "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lines.Rows.Count == 0) return;
            DataRow h = lines.Rows[0];
            if (Convert.ToString(h["OrderStatus"]) != Paid)
            {
                MessageBox.Show("A receipt can only be printed once the order has been paid.", "Receipt",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = 0;
            foreach (DataRow r in lines.Rows) total += Convert.ToDecimal(r["LineTotal"]);
            DateTime paidOn = h["ConfirmedDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(h["ConfirmedDate"]);

            PrintDocument doc = new PrintDocument();
            doc.DocumentName = "Receipt " + orderRef;
            doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 320, 520 + 13 * lines.Rows.Count);
            doc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);

            doc.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                int y = 10;
                using (Font fSmall = new Font("Consolas", 7.5f))
                using (Font fBold = new Font("Consolas", 8.5f, FontStyle.Bold))
                using (Font fBig = new Font("Consolas", 11, FontStyle.Bold))
                using (Font fTiny = new Font("Consolas", 6.5f))
                using (Pen dashed = new Pen(Color.Gray, 0.8f))
                {
                    dashed.DashPattern = new float[] { 4, 4 };

                    // Faint logo watermark, as on the till receipt (skipped if the image is missing).
                    try
                    {
                        string path = Path.Combine(Application.StartupPath, "ROBYN SUNRISE IMAGE.jpeg");
                        if (File.Exists(path))
                            using (Image logo = Image.FromFile(path))
                            {
                                var attr = new System.Drawing.Imaging.ImageAttributes();
                                var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.09f };
                                attr.SetColorMatrix(cm);
                                g.DrawImage(logo, new Rectangle(35, 180, 210, 210), 0, 0, logo.Width, logo.Height, GraphicsUnit.Pixel, attr);
                            }
                    }
                    catch { }

                    // Header
                    g.DrawString("ROBYN SUNRISE", fBig, Brushes.Black, 100, y); y += 20;
                    g.DrawString("ERF 226, N1, TOUWSRIVIER, BREEDE VALLEY 6688", fTiny, Brushes.Black, 10, y); y += 11;
                    g.DrawString("Tel 021 262 9833", fTiny, Brushes.Black, 10, y); y += 13;
                    g.DrawLine(dashed, 5, y, 300, y); y += 7;
                    g.DrawString("TAX INVOICE    VAT REG NO. 4670117748", fTiny, Brushes.Black, 5, y); y += 12;
                    g.DrawString("ONLINE ORDER - PAID ON " + (Convert.ToString(h["DeliveryOption"]) == "Delivery" ? "DELIVERY" : "COLLECTION"), fBold, Brushes.Black, 5, y); y += 14;
                    g.DrawLine(dashed, 5, y, 300, y); y += 8;

                    // Order details
                    g.DrawString("Order:    " + orderRef, fBold, Brushes.Black, 5, y); y += 13;
                    g.DrawString("Ordered:  " + Convert.ToDateTime(h["SaleDate"]).ToString("dd-MM-yyyy HH:mm"), fSmall, Brushes.Black, 5, y); y += 12;
                    g.DrawString("Customer: " + Convert.ToString(h["Customer"]).ToUpper(), fSmall, Brushes.Black, 5, y); y += 12;
                    if (h["ContactNumber"] != DBNull.Value)
                    {
                        g.DrawString("Phone:    " + Convert.ToString(h["ContactNumber"]), fSmall, Brushes.Black, 5, y); y += 12;
                    }
                    y += 3;
                    g.DrawLine(dashed, 5, y, 300, y); y += 8;

                    // Items
                    g.DrawString("QTY  PRODUCT              AMOUNT", fBold, Brushes.Black, 5, y); y += 12;
                    g.DrawLine(dashed, 5, y, 300, y); y += 6;
                    foreach (DataRow r in lines.Rows)
                    {
                        string name = Convert.ToString(r["ProductName"]).Trim().ToUpper();
                        if (name.Length > 18) name = name.Substring(0, 18);
                        string qty = Convert.ToInt32(r["Qty"]).ToString();
                        decimal amount = Convert.ToDecimal(r["LineTotal"]);
                        g.DrawString(qty.PadRight(4) + " " + name.PadRight(18) + " " + amount.ToString("0.00", CultureInfo.InvariantCulture).PadLeft(9),
                                     fSmall, Brushes.Black, 5, y);
                        y += 13;
                    }
                    g.DrawLine(dashed, 5, y, 300, y); y += 8;

                    // Totals (prices include 15% VAT)
                    decimal vat = Math.Round(total * 15m / 115m, 2);
                    g.DrawString("R", fSmall, Brushes.Black, 150, y);
                    g.DrawString("Total", fBold, Brushes.Black, 170, y);
                    g.DrawString(total.ToString("0.00", CultureInfo.InvariantCulture), fBold, Brushes.Black, 230, y); y += 14;
                    g.DrawString("15% VAT incl.", fSmall, Brushes.Black, 120, y);
                    g.DrawString(vat.ToString("0.00", CultureInfo.InvariantCulture), fSmall, Brushes.Black, 230, y); y += 15;
                    g.DrawLine(dashed, 5, y, 300, y); y += 8;

                    // Payment
                    g.DrawString("Paid by:  " + Convert.ToString(h["PaymentOption"]), fSmall, Brushes.Black, 5, y); y += 12;
                    g.DrawString("Paid on:  " + paidOn.ToString("dd-MM-yyyy HH:mm"), fSmall, Brushes.Black, 5, y); y += 12;
                    g.DrawString("Served by: " + Convert.ToString(h["ConfirmedBy"]).ToUpper(), fSmall, Brushes.Black, 5, y); y += 18;

                    g.DrawString("RETAIN YOUR SLIP AS PROOF OF PAYMENT", fSmall, Brushes.Black, 15, y); y += 12;
                    g.DrawString("Thank you for shopping with ROBYN SUNRISE!", fBold, Brushes.Black, 10, y);
                }
            };

            using (PrintPreviewDialog prv = new PrintPreviewDialog())
            {
                prv.Document = doc;
                prv.Text = "Receipt - " + orderRef;
                prv.WindowState = FormWindowState.Maximized;
                prv.ShowDialog(this);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Closing returns to the main menu (see Navigator.cs).
            this.Close();
        }
    }
}
