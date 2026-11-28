using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

using TextBox = System.Windows.Forms.TextBox;

namespace FarmPOS
{
    public partial class Form4 : BaseForm
    {

        public Form4()
        {
            InitializeComponent();
            //dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;
            //dataGridView1.CellValidating += dataGridView1_CellValidating;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.productTableAdapter1.Fill(this.ist3bzDataSet.Product);

            // Only "Enter Quantity" can be typed in. Price and stock come from the
            // database and are changed in Product management or on the website.
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.ReadOnly = col.Index != 5;

            // Limit Max
            textBox4.MaxLength = 16;
            textBox7.MaxLength = 3;
            textBox6.MaxLength = 5;

            // Disable payment sections at start
            groupBox2.Enabled = false;
            groupBox3.Enabled = false;

            textBox1.ReadOnly = true; // so user can't type in it

            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox1.SelectedIndex = -1; // nothing selected

            button3.Enabled = false;
            button2.Enabled = false;
        }





        private void button1_Click(object sender, EventArgs e)
        {
            // Commit any pending edits
            dataGridView1.EndEdit();

            // Validate that at least one product has a quantity entered
            bool hasQuantity = false;
            
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                int qtySold = 0;
                if (row.Cells[5].Value != null)
                    int.TryParse(row.Cells[5].Value.ToString(), out qtySold);

               

                // 🔹 Check if quantity is greater than 0
                if (qtySold > 0)
                    hasQuantity = true;
            }

            if (!hasQuantity)
            {
                MessageBox.Show("Please enter quantity for at least one product before proceeding.",
                                "No Items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop execution if no quantity entered
            }

            // Continue with total calculation logic
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                dataGridView1.EndEdit();
                if (row.IsNewRow) continue;

                var qtyObj = row.Cells[5].Value;
                var priceObj = row.Cells[2].Value;

                if (qtyObj != null && priceObj != null)
                {
                    if (int.TryParse(qtyObj.ToString(), out int qty) &&
                        decimal.TryParse(priceObj.ToString(), out decimal price))
                    {
                        int qtyOnHand = Convert.ToInt32(row.Cells[4].Value);

                        if (qty > qtyOnHand)
                        {
                            MessageBox.Show($"Not enough stock for {row.Cells[1].Value}. Available: {qtyOnHand}",
                                            "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            row.Cells[5].Value = null;
                            continue;
                        }

                        total += price * qty;
                    }
                }
            }

            if (total > 0)
            {
                textBox1.Text = total.ToString("F2");
                groupBox2.Enabled = true;
                groupBox3.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please enter quantity for at least one product.", "No Items",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                groupBox2.Enabled = false;
                groupBox3.Enabled = false;
            }
        }

        




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            // Only for EnterQuantity column. Index = 5
            if (dataGridView1.CurrentCell.ColumnIndex == 5)
            {

                System.Windows.Forms.TextBox tb = e.Control as System.Windows.Forms.TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= Quantity_KeyPress; // avoid double hook
                    tb.KeyPress += Quantity_KeyPress;
                }
            }
        }

        private void Quantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Only validate EnterQuantity column
            if (e.ColumnIndex == 5)
            {
                dataGridView1.Rows[e.RowIndex].ErrorText = "";

                string input = e.FormattedValue.ToString();

                // Skip if empty
                if (string.IsNullOrWhiteSpace(input)) return;

                int enteredQty;
                int qtyOnHand = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["QuantityOnHand"].Value);

                // 1. Must be positive number
                if (!int.TryParse(input, out enteredQty) || enteredQty <= 0)
                {
                    dataGridView1.Rows[e.RowIndex].ErrorText = "Quantity must be a positive number";
                    e.Cancel = true; // keep them in the cell
                    return;
                }

                // 2. Must not be greater than stock
                if (enteredQty > qtyOnHand)
                {
                    MessageBox.Show($"Not enough stock. Available: {qtyOnHand}", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dataGridView1.Rows[e.RowIndex].ErrorText = $"Max allowed: {qtyOnHand}";
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // block letters
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // block numbers
            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '/')
            {
                e.Handled = true;
            }

            // Auto add / after 2 digits
            if (char.IsDigit(e.KeyChar) && textBox6.Text.Length == 2 && !textBox6.Text.Contains("/"))
            {
                textBox6.Text += "/";
                textBox6.SelectionStart = textBox6.Text.Length;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
       
            // 1. Payment method must be selected first - blocks card filling if not selected
            if (comboBox1.SelectedItem == null || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Payment Method first!", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            string method = comboBox1.SelectedItem.ToString();
            decimal total = 0;
            decimal.TryParse(textBox1.Text, out total);

            // 2. CASH LOGIC - Amount TextBox ONLY selectable here
            if (method == "Cash")
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please enter Amount!", "Cash Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox2.Focus();
                    return;
                }

                decimal tendered;
                if (!decimal.TryParse(textBox2.Text, out tendered))
                {
                    MessageBox.Show("Amount must be numbers only!", "Cash Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (tendered < total)
                {
                    MessageBox.Show($"Insufficient Cash! Total is R{total:0.00}", "Cash Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                textBox3.Text = (tendered - total).ToString("0.00");
                button2.Enabled = true; // Now allow Generate Receipt
                MessageBox.Show("Cash Payment Validated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // 3. CARD LOGIC - Amount NOT selectable, Card validation required
            else if (method == "Card")
            {
                // Card Number = textBox4 - must be 16 digits
                if (string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Card Number is required!", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox4.Focus();
                    return;
                }
                string cardNum = textBox4.Text.Replace(" ", "");
                if (cardNum.Length != 16 || !cardNum.All(char.IsDigit))
                {
                    MessageBox.Show("Card Number must be exactly 16 digits, numbers only!", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox4.Focus();
                    return;
                }

                // CVV = textBox7 - must be 3 digits
                if (string.IsNullOrWhiteSpace(textBox7.Text))
                {
                    MessageBox.Show("CVV/CVC is required!", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox7.Focus();
                    return;
                }
                if (textBox7.Text.Length != 3 || !textBox7.Text.All(char.IsDigit))
                {
                    MessageBox.Show("CVV must be 3 digits!", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox7.Focus();
                    return;
                }

                // Expiry = textBox6 - must be MM/YY and not expired
                if (string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    MessageBox.Show("Expiry Date is required! Format MM/YY", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox6.Focus();
                    return;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(textBox6.Text, @"^(0[1-9]|1[0-2])\/\d{2}$"))
                {
                    MessageBox.Show("Expiry must be MM/YY. Example: 09/28", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox6.Focus();
                    return;
                }

                // Check expired
                try
                {
                    var parts = textBox6.Text.Split('/');
                    int mm = int.Parse(parts[0]);
                    int yy = int.Parse("20" + parts[1]);
                    DateTime expDate = new DateTime(yy, mm, DateTime.DaysInMonth(yy, mm));
                    if (expDate < DateTime.Now)
                    {
                        MessageBox.Show("Card has expired!", "Card Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch { }

                // Valid card
                groupBox2.Enabled = true; // Cash group abled
                textBox2.Text = textBox1.Text; // Amount = Total for card
                textBox3.Text = "0.00";
                button2.Enabled = false; // Allow receipt
                MessageBox.Show("Card Payment Validated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
        

        private void button4_Click(object sender, EventArgs e)
        {
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem?.ToString() != "Cash")
                return;

            if (decimal.TryParse(textBox1.Text, out decimal total) &&
                decimal.TryParse(textBox2.Text, out decimal paid))
            {
                decimal change = paid - total;
                textBox3.Text = change >= 0 ? change.ToString("N2") : "0.00";
                button2.Enabled = change >= 0 && total > 0;
            }
            else
            {
                textBox3.Text = "0.00";
                button2.Enabled = false;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            // 1. No payment selected - block everything
            if (comboBox1.SelectedItem == null || comboBox1.SelectedIndex == -1)
            {
                textBox2.Text = "";
                textBox3.Text = "";
                textBox2.ReadOnly = true;
                textBox2.Enabled = false; // amount cannot be typed
                textBox3.ReadOnly = true;

                groupBox2.Enabled = false; // Cash group
                groupBox3.Enabled = false; // Card group - cannot fill card if no method
                textBox4.Clear(); // Card Number
                textBox6.Clear(); // Expiry
                textBox7.Clear(); // CVV
                button3.Enabled = false;
                return;
            }

            string method = comboBox1.SelectedItem.ToString();

            if (method == "Cash")
            {
                // CASH: Amount CAN be entered, Card CANNOT
                groupBox2.Enabled = true;
                groupBox3.Enabled = false;

                textBox2.ReadOnly = false; // <-- FIX: make amount editable for Cash only
                textBox2.Enabled = true;
                textBox2.Clear();
                textBox2.Focus();

                textBox3.ReadOnly = true; // Change auto
                textBox3.Text = "";

                textBox4.Clear();
                textBox6.Clear();
                textBox7.Clear();

                button3.Enabled = true;
            }
            else if (method == "Card")
            {
                // CARD: Amount CANNOT be entered, Card CAN
                groupBox2.Enabled = false;
                groupBox3.Enabled = true;

                textBox2.ReadOnly = true; // <-- Amount not selectable
                textBox2.Enabled = false;
                textBox2.Text = textBox1.Text; // Card = exact total
                textBox3.Text = "0.00";

                textBox4.Enabled = true; // Card Number
                textBox6.Enabled = true; // Expiry
                textBox7.Enabled = true; // CVV
                textBox4.Focus();

                button3.Enabled = true;
            }
        }
            
        private void CalculateChange()
        {
            decimal total = 0;
            decimal amount = 0;

            decimal.TryParse(textBox1.Text, out total);  // Order Total
            decimal.TryParse(textBox2.Text, out amount); // Amount Paid

            if (comboBox1.SelectedItem?.ToString() == "Cash")
            {
                decimal change = amount - total;
                if (change < 0) change = 0; // no negative change
                textBox3.Text = change.ToString("C2"); // R currency format
            }
            else if (comboBox1.SelectedItem?.ToString() == "Card")
            {
                textBox3.Text = (0m).ToString("C2"); // R0.00
            }
        }

        // ADD THIS TOO: Only allow numbers in Amount box
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow numbers, backspace, and 1 decimal point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        // ADD THIS: Recalculate change while typing
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem?.ToString() == "Cash")
                CalculateChange();
        }

        private void textBox2_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and 1 decimal point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow 1 decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem?.ToString() == "Cash")
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please enter an amount for Cash payment.", "Amount Required", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal orderTotal = decimal.Parse(textBox1.Text);
                decimal amount = decimal.Parse(textBox2.Text);

                if (amount < orderTotal)
                {
                    MessageBox.Show($"Amount R{amount:0.00} cannot be less than Order Total R{orderTotal:0.00}.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox2.Clear(); // CLEAR AFTER OK
                    textBox2.Focus();
                    return;
                }
            }

            {

                // Validate essential selections
                if (Session.CustomerID == 0)
                {
                    MessageBox.Show("Please select a Customer from Information Management first.", "Missing Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Session.StaffID == 0)
                {
                    MessageBox.Show("Staff login not detected. Please log in again.", "Missing Staff", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Payment Method.", "Missing Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                {
                    // Check if payment method is Card
                    if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Card")
                    {
                        // Validate card fields
                        if (string.IsNullOrWhiteSpace(textBox4.Text))
                        {
                            MessageBox.Show("Card Number is required. Please enter a valid 16-digit card number.", "Missing Card Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(textBox5.Text))
                        {
                            MessageBox.Show("Cardholder Name is required. Please enter the name exactly as it appears on the card.", "Missing Cardholder Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(textBox7.Text))
                        {
                            MessageBox.Show("CVV/CVC is required. Please enter the 3-digit security code found on the back of your card.", "Missing CVV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(textBox6.Text))
                        {
                            MessageBox.Show("Expiry Date is required. Please enter the date in MM/YY format.", "Missing Expiry Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!DateTime.TryParseExact(textBox6.Text, "MM/yy", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
                        {
                            MessageBox.Show("Expiry Date must be in MM/YY format. Example: 12/27", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // If all fields are valid, prompt user to click Done
                        if (!button5.Enabled)
                        {
                            MessageBox.Show("Please click 'Done' to confirm your card details before proceeding with payment.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }



                }
                // Determine delivery option
                string deliveryOption = radioButtonDelivery.Checked ? "Delivery" : radioButtonPickup.Checked ? "Pickup" : "";
                if (string.IsNullOrEmpty(deliveryOption))
                {
                    MessageBox.Show("Please select Delivery or Pickup.", "Missing Delivery Option", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Prepare values
                string paymentMethod = comboBox1.SelectedItem.ToString();

                // M4: one connection string for the whole app (App.config), the same
                // database the website uses - so both systems see the same stock.
                string connectionString = Properties.Settings.Default.ist3bzConnectionString;

                SqlConnection conn = null;
                SqlTransaction transaction = null;
                int linesSaved = 0;
                try
                {
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int qtySold = 0;
                        if (row.Cells[5].Value != null)
                            int.TryParse(row.Cells[5].Value.ToString(), out qtySold);
                        if (qtySold <= 0) continue;

                        int productID = Convert.ToInt32(row.Cells[0].Value);
                        string productName = Convert.ToString(row.Cells[1].Value);
                        decimal price = Convert.ToDecimal(row.Cells[2].Value);
                        decimal lineTotal = price * qtySold;

                        // A. Take the stock off INSIDE the database, in one step.
                        //    It only succeeds if there is still enough stock and the price
                        //    has not changed since this screen loaded. If a website order
                        //    sold the stock in the meantime, nothing is overwritten.
                        using (SqlCommand cmdStock = new SqlCommand(
                            @"UPDATE Product
                                 SET QuantityOnHand = QuantityOnHand - @sold
                               WHERE ProductID = @id
                                 AND QuantityOnHand >= @sold
                                 AND Price = @price", conn, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@sold", qtySold);
                            cmdStock.Parameters.AddWithValue("@id", productID);
                            cmdStock.Parameters.AddWithValue("@price", price);

                            if (cmdStock.ExecuteNonQuery() == 0)
                            {
                                string now = DescribeCurrentProduct(conn, transaction, productID);
                                transaction.Rollback();
                                transaction = null;
                                MessageBox.Show(
                                    $"'{productName}' changed since this screen was loaded (for example a website order or a price change).\n\n" +
                                    $"Now in the database: {now}\n\n" +
                                    "Nothing was saved. Click 'Refresh / New Sale' to load the latest stock and prices, then try again.",
                                    "Stock or price changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // B. Sale header (one per product line, as before).
                        int saleId;
                        using (SqlCommand cmdSale = new SqlCommand(
                            @"INSERT INTO Sale (CustomerID, StaffID, TotalAmount, DeliveryOption, PaymentOption, SaleDate, ProductID, ProductName)
                              VALUES (@cust, @staff, @total, @delivery, @payment, @date, @pid, @pname);
                              SELECT CAST(SCOPE_IDENTITY() AS int);", conn, transaction))
                        {
                            cmdSale.Parameters.AddWithValue("@cust", Session.CustomerID);
                            cmdSale.Parameters.AddWithValue("@staff", Session.StaffID);
                            cmdSale.Parameters.AddWithValue("@total", lineTotal);
                            cmdSale.Parameters.AddWithValue("@delivery", deliveryOption);
                            cmdSale.Parameters.AddWithValue("@payment", paymentMethod);
                            cmdSale.Parameters.AddWithValue("@date", DateTime.Now);
                            cmdSale.Parameters.AddWithValue("@pid", productID);
                            cmdSale.Parameters.AddWithValue("@pname", productName);
                            saleId = (int)cmdSale.ExecuteScalar();
                        }

                        // C. Sale line. M4: the till now writes SaleItem too, exactly like
                        //    the website, so till sales appear in the reports and in the
                        //    customer's "My Orders" page.
                        using (SqlCommand cmdItem = new SqlCommand(
                            @"INSERT INTO SaleItem (SaleID, ProductID, SaleItemQuantity, SaleItemPrice, SalePrice)
                              VALUES (@sid, @pid, @qty, @price, @line)", conn, transaction))
                        {
                            cmdItem.Parameters.AddWithValue("@sid", saleId);
                            cmdItem.Parameters.AddWithValue("@pid", productID);
                            cmdItem.Parameters.AddWithValue("@qty", qtySold);
                            cmdItem.Parameters.AddWithValue("@price", price);
                            cmdItem.Parameters.AddWithValue("@line", lineTotal);
                            cmdItem.ExecuteNonQuery();
                        }

                        linesSaved++;
                    }

                    if (linesSaved == 0)
                    {
                        transaction.Rollback();
                        transaction = null;
                        MessageBox.Show("No quantities entered - nothing to save.", "No Items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    transaction.Commit();
                    transaction = null;

                    MessageBox.Show(
                        $"Payment confirmed. {linesSaved} product line(s) saved for Customer {Session.CustomerID}.\n\n" +
                        "Stock has been updated in the database, so the website and the reports already show it.\n" +
                        "Print the receipt, then click 'Refresh / New Sale' for the next customer.",
                        "Successful Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Stop the same sale being saved twice. The grid is NOT cleared here,
                    // because the receipt is printed from it.
                    button3.Enabled = false;
                    button2.Enabled = true;
                    button1.Enabled = false;
                    dataGridView1.ReadOnly = true;
                }
                catch (SqlException ex)
                {
                    TryRollback(transaction);
                    MessageBox.Show("The sale could not be saved, so nothing was changed.\n\nDatabase message: " + ex.Message,
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    TryRollback(transaction);
                    MessageBox.Show("The sale could not be saved, so nothing was changed.\n\n" + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (conn != null) conn.Dispose();
                }
            }
        }

        /// <summary>Reads a product's current stock and price, for the "changed" message.</summary>
        private static string DescribeCurrentProduct(SqlConnection conn, SqlTransaction tx, int productID)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT QuantityOnHand, Price FROM Product WHERE ProductID = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", productID);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return "product no longer exists";
                    return $"{r.GetValue(0)} in stock at R{Convert.ToDecimal(r.GetValue(1)):0.00}";
                }
            }
        }

        private static void TryRollback(SqlTransaction tx)
        {
            try { if (tx != null) tx.Rollback(); } catch { /* connection already gone */ }
        }

        /// <summary>
        /// M4 consistency: reloads the products from the database (so stock sold on the
        /// website, and price or stock changes made by the manager, show here) and
        /// starts a clean sale. The selected customer is kept.
        /// </summary>
        private void btnNewSale_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.EndEdit();
                this.productTableAdapter1.Fill(this.ist3bzDataSet.Product);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reload products from the database.\n\n" + ex.Message,
                                "Refresh failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearForm();

            dataGridView1.ReadOnly = false;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.ReadOnly = col.Index != 5;   // only "Enter Quantity" can be typed in

            button1.Enabled = true;
            button3.Enabled = false;
            button2.Enabled = false;
            groupBox2.Enabled = false;
            groupBox3.Enabled = false;
        }

        private void ClearForm()
        {
            // Reset payment section
            textBox1.Clear(); // Order Total
            textBox2.Clear(); // Amount Paid
            textBox3.Clear(); // Change
            comboBox1.SelectedIndex = -1; // Payment Method

            radioButtonDelivery.Checked = false;
            radioButtonPickup.Checked = false;

            // Card details
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();

            // Clear quantities in the product grid
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                    row.Cells["EnterQuantity"].Value = null;
            }
            // The selected customer (Session.CustomerID) is kept on purpose.
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // USE YOUR TEXTBOXES DIRECTLY - no DB needed
                string orderTotalText = textBox1.Text; // from your screenshot 149.00
                string amountText = textBox2.Text; // 149
                string changeText = textBox3.Text; // R0,00
                string paymentMethod = comboBox1.Text; // Cash
                string delivery = radioButtonPickup.Checked ? "Pickup" : "Delivery";

                PrintDocument printDoc = new PrintDocument();
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 320, 850);
                printDoc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);

                printDoc.PrintPage += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    int y = 10;
                    Font fSmall = new Font("Consolas", 7.5f);
                    Font fBold = new Font("Consolas", 8.5f, FontStyle.Bold);
                    Font fBig = new Font("Consolas", 11, FontStyle.Bold);
                    Pen dashed = new Pen(Color.Gray, 0.8f);
                    dashed.DashPattern = new float[] { 4, 4 };

                    // --- 1. WATERMARK LOGO ---
                    try
                    {
                        string path = Path.Combine(Application.StartupPath, "ROBYN SUNRISE IMAGE.jpeg");
                        if (File.Exists(path))
                        {
                            Image logo = Image.FromFile(path);
                            var attr = new System.Drawing.Imaging.ImageAttributes();
                            var cm = new System.Drawing.Imaging.ColorMatrix();
                            cm.Matrix33 = 0.09f; // 9% opacity
                            attr.SetColorMatrix(cm);
                            g.DrawImage(logo, new Rectangle(35, 180, 210, 210), 0, 0, logo.Width, logo.Height, GraphicsUnit.Pixel, attr);
                        }
                    }
                    catch { }

                    // --- 2. HEADER ---
                    g.DrawString("ROBYN SUNRISE", fBig, Brushes.Black, 100, y); y += 20;
                    g.DrawString($"6880 BREEDE VALLEY, CAPE TOWN {DateTime.Now:HH:mm:ss}", fSmall, Brushes.Black, 10, y); y += 12;
                    g.DrawString($"3005 C189 @ 016 20.26.4.6", fSmall, Brushes.Black, 10, y); y += 12;
                    g.DrawString($"JOSUE - ADMINISTRATOR", fSmall, Brushes.Black, 10, y); y += 15;
                    g.DrawLine(dashed, 5, y, 300, y); y += 7;
                    g.DrawString("TAX INVOICE    VAT REG NO. 4670117748", new Font("Consolas", 6.5f), Brushes.Black, 5, y); y += 12;
                    g.DrawLine(dashed, 5, y, 300, y); y += 10;

                    // --- 3. ITEMS FROM YOUR GRID (no barcode) ---
                    g.DrawString("QTY  PRODUCT              PRICE", fBold, Brushes.Black, 5, y); y += 12;
                    g.DrawLine(dashed, 5, y, 300, y); y += 6;

                    decimal calcTotal = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var qtyCell = row.Cells[5].Value;
                        if (qtyCell == null || qtyCell.ToString() == "") continue;

                        string qty = qtyCell.ToString();
                        string name = row.Cells[1].Value?.ToString() ?? "";
                        if (name.Length > 16) name = name.Substring(0, 16);
                        string price = row.Cells[2].Value?.ToString() ?? "0";

                        decimal linePrice = 0;
                        decimal.TryParse(price, out linePrice);
                        int q = 0; int.TryParse(qty, out q);
                        calcTotal += linePrice * q;

                        // format like real till: 1.00X LAMB CARCASS  149.00
                        string line = $"{qty.PadRight(4)} {name.ToUpper().PadRight(18)} {linePrice,7:0.00}";
                        g.DrawString(line, fSmall, Brushes.Black, 5, y);
                        y += 13;
                    }
                    g.DrawLine(dashed, 5, y, 300, y); y += 8;

                    // --- 4. TOTALS using your textboxes ---
                    if (!decimal.TryParse(orderTotalText, out calcTotal)) calcTotal = 149;
                    decimal tendered = 0; decimal.TryParse(amountText, out tendered);
                    decimal change = 0;
                    decimal.TryParse(changeText.Replace("R", "").Replace(",", "."), out change);
                    decimal vat = Math.Round(calcTotal * 15 / 115, 2);

                    
                    g.DrawString($"R", fSmall, Brushes.Black, 150, y);
                    g.DrawString($"Total", fSmall, Brushes.Black, 170, y);
                    g.DrawString($"{calcTotal:0.00}", fSmall, Brushes.Black, 230, y); y += 13;

                    g.DrawString($"R", fSmall, Brushes.Black, 150, y);
                    g.DrawString($"Tendered", fSmall, Brushes.Black, 170, y);
                    g.DrawString($"{tendered:0.00}", fSmall, Brushes.Black, 230, y); y += 13;

                    g.DrawString($"R", fSmall, Brushes.Black, 150, y);
                    g.DrawString($"Change", fSmall, Brushes.Black, 170, y);
                    g.DrawString($"{change:0.00}", fBold, Brushes.Black, 230, y); y += 15;

                    g.DrawLine(dashed, 5, y, 300, y); y += 8;
                    g.DrawString($"15% VAT on INV", fSmall, Brushes.Black, 120, y);
                    g.DrawString($"{vat:0.00}", fSmall, Brushes.Black, 230, y); y += 12;
                    g.DrawString($"Round Down", fSmall, Brushes.Black, 120, y);
                    g.DrawString($"0.00", fSmall, Brushes.Black, 230, y); y += 15;

                    g.DrawString($"Inv: 016R{tendered:000} {DateTime.Now:HH:mm:ss} {DateTime.Now:dd-MM-yyyy}", fSmall, Brushes.Black, 5, y); y += 20;
                    
                    g.DrawString("Thank you for shopping with us!", fSmall, Brushes.Black, 15, y); y += 12;
                    g.DrawString($"Payment: {paymentMethod} | {delivery}", fSmall, Brushes.Black, 15, y); y += 12;
                    g.DrawString("RETAIN YOUR TILL SLIP AS PROOF", fSmall, Brushes.Black, 15, y); y += 12;
                    g.DrawString("Thank you for shopping with ROBYN SUNRISE!", fBold, Brushes.Black, 10, y);
                };

                PrintPreviewDialog prv = new PrintPreviewDialog();
                prv.Document = printDoc;
                prv.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Receipt Error: " + ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form1());

        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            // Only check if payment is Cash
            if (comboBox1.SelectedItem?.ToString() != "Cash") return;

            if (string.IsNullOrWhiteSpace(textBox2.Text)) return;

            // Get Order Total - CHANGE THIS NAME to your Order Total textbox name
            // In your form it might be txtOrderTotal or textBox4
            if (!decimal.TryParse(textBox1.Text, out decimal orderTotal))
            {
                return;
            }

            if (!decimal.TryParse(textBox2.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid numeric amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            // CHECK: Amount must be >= Order Total
            if (amount < orderTotal)
            {
                MessageBox.Show($"Amount R{amount:0.00} is less than Order Total R{orderTotal:0.00}. Amount must be greater than or equal to Order Total.", "Insufficient Amount", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // AFTER OK, CLEAR IT
                textBox2.Clear();
                textBox3.Text = (0m).ToString("C2"); // Reset change to R0.00
                textBox2.Focus(); // Put cursor back to Amount box to re-enter
            }
            else
            {
                // If OK, calculate change
                decimal change = amount - orderTotal;
                textBox3.Text = change.ToString("C2"); // R currency format
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 helpPage = new Form6();
            helpPage.Show();
        }
    }
}




