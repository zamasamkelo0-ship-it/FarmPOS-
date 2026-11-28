using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FarmPOS
{
    public partial class Form5 : BaseForm
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            this.inventoryTableAdapter1.Fill(this.ist3bzDataSet.Inventory);
            this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // M4: search by FILTERING the bound list instead of replacing the grid's
            // data source. Before, the search results were a separate copy, so an
            // "Update Inventory" after a search changed nothing in the database.
            string searchText = textBox1.Text.Trim().Replace("'", "''");

            inventoryBindingSource.Filter = searchText.Length == 0
                ? null
                : "ItemName LIKE '" + searchText.Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]") + "%'";

            if (inventoryBindingSource.Count == 0)
            {
                MessageBox.Show("No inventory found starting with: '" + textBox1.Text.Trim() + "'",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                inventoryBindingSource.Filter = null;
            }
        }

        /// <summary>
        /// M4 consistency: reload inventory and suppliers from the database so changes
        /// made on the website (Admin > Manage Inventory) show here.
        /// </summary>
        private void btnRefreshInventory_Click(object sender, EventArgs e)
        {
            ReloadInventory();
            this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier);
        }

        private void ReloadInventory()
        {
            try
            {
                string filter = inventoryBindingSource.Filter;
                this.inventoryTableAdapter1.Fill(this.ist3bzDataSet.Inventory);
                inventoryBindingSource.Filter = filter;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reload inventory from the database.\n\n" + ex.Message,
                                "Refresh failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            int inventoryID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string itemName = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);

            int changeQty;
            int delta;

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                if (!int.TryParse(textBox2.Text, out changeQty) || changeQty <= 0)
                {
                    MessageBox.Show("Enter a valid positive number for increase.");
                    return;
                }
                delta = changeQty;
            }
            else if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                if (!int.TryParse(textBox3.Text, out changeQty) || changeQty <= 0)
                {
                    MessageBox.Show("Enter a valid positive number for decrease.");
                    return;
                }
                delta = -changeQty;
            }
            else
            {
                MessageBox.Show("Enter a value in Increase or Decrease box.");
                return;
            }

            try
            {
                // M4: change the quantity INSIDE the database (add/subtract), so a change
                // made on the website a moment ago is never overwritten by this screen's
                // older number. The website's Manage Inventory page does the same.
                int? newQty = null;
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ist3bzConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE Inventory
                         SET QuantityOnHand = ISNULL(QuantityOnHand, 0) + @delta
                      OUTPUT inserted.QuantityOnHand
                       WHERE InventoryID = @id
                         AND ISNULL(QuantityOnHand, 0) + @delta >= 0", conn))
                {
                    cmd.Parameters.AddWithValue("@delta", delta);
                    cmd.Parameters.AddWithValue("@id", inventoryID);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value) newQty = Convert.ToInt32(result);
                }

                if (newQty == null)
                {
                    MessageBox.Show("Quantity cannot go below 0. The current stock in the database is shown after refresh.",
                                    "Not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Inventory updated successfully: {itemName} now has {newQty}.\n\nThe website shows the same number.",
                                    "Inventory updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox2.Clear();
                    textBox3.Clear();
                }

                // Refresh grid to show what is really in the database
                ReloadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating inventory: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {// 1. Commit any cell being edited
            this.Validate();
            this.supplierBindingSource.EndEdit(); // use your BindingSource name

            DataTable dt = this.ist3bzDataSet.Supplier;
            string errorMsg = "";


            // 2. Loop through all new/modified rows
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
                {
                    string name = row["SupplierName"].ToString().Trim();
                    string contact = row["ContactNumber"].ToString().Trim();
                    string address = row["Address"].ToString().Trim();
                    string email = row["Email"].ToString().Trim();

                    // Validation 1: SupplierName required
                    if (string.IsNullOrEmpty(name))
                    {
                        errorMsg += "Supplier Name is required.\n";
                    }

                    // Validation 2: Contact Number - Must start with 0 and be max 10 digits
                    if (string.IsNullOrEmpty(contact))
                    {
                        errorMsg += "Contact Number is required.\n";
                    }
                    else if (!Regex.IsMatch(contact, @"^0\d{9}$")) // starts with 0, then 9 more digits = 10 total
                    {
                        errorMsg += "Contact Number must start with '0' and be exactly 10 digits. Example: 0825551111\n";
                    }

                    // Validation 3: Address - Must be "HouseNumber Street Name" with a space
                    if (string.IsNullOrEmpty(address))
                    {
                        errorMsg += "Address is required.\n";
                    }
                    else if (!Regex.IsMatch(address, @"^\d+\s+[a-zA-Z0-9\s]+$")) // 1 or more digits, space, then text
                    {
                        errorMsg += "Address format is incorrect. It should be 'HouseNumber Street Name'. Example: 131 Clare Road\n";
                    }

                    // Validation 4: Email - Must be valid email format
                    if (string.IsNullOrEmpty(email))
                    {
                        errorMsg += "Email is required.\n";
                    }
                    else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        errorMsg += "Email format is incorrect. Example: test@gmail.com\n";
                    }
                }
            }

            // 3. If any errors, show them and stop
            if (!string.IsNullOrEmpty(errorMsg))
            {
                MessageBox.Show("Please fix the following errors:\n\n" + errorMsg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // don't save
            }

            // 4. If all good, save to database
            try
            {
                this.supplierTableAdapter1.Update(this.ist3bzDataSet.Supplier); // use your TableAdapter + DataSet name
                this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier); // refresh to get real IDs

                MessageBox.Show("Supplier(s) saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving to database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 1. Check if a row is actually selected
            if (dataGridView2.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a supplier row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Get Supplier Name for confirmation message
            string supplierName = dataGridView2.CurrentRow.Cells[1].ColumnIndex >= 0
                                  ? dataGridView2.CurrentRow.Cells[1].Value.ToString()
                                  : "this supplier";

            // 3. Ask for confirmation
            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{supplierName}'?",
                                   "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // 4. Mark the row for deletion in the DataSet
                    this.supplierBindingSource.RemoveCurrent(); // use your BindingSource name

                    // 5. Save the deletion to SQL Database
                    this.supplierTableAdapter1.Update(this.ist3bzDataSet.Supplier); // use your TableAdapter + DataSet name

                    // 6. Refresh the grid
                    this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier);

                    MessageBox.Show("Supplier deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting supplier: " + ex.Message + "\n\nNote: Cannot delete if this supplier is used in Inventory.",
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // If error, reload to undo the delete in grid
                    this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // 1. Finish editing current cell
            this.Validate();
            this.supplierBindingSource.EndEdit(); // <-- use your Supplier BindingSource name

            DataTable dt = this.ist3bzDataSet.Supplier; // <-- use your DataSet + Table name
            string errorMsg = "";
            bool hasError = false;

            // 2. Loop only through rows that were modified
            foreach (DataRow row in dt.GetChanges(DataRowState.Modified).Rows)
            {
                string contact = row["ContactNumber"].ToString().Trim();
                string address = row["Address"].ToString().Trim();
                string email = row["Email"].ToString().Trim();
                string name = row["SupplierName"].ToString().Trim();

                // Contact: must be 10 digits and start with 0
                if (!Regex.IsMatch(contact, @"^0\d{9}$"))
                {
                    errorMsg += $"Supplier '{name}': Contact Number must be 10 digits and start with '0'. Example: 0821234567\n";
                    hasError = true;
                }

                // Address: must be "HouseNumber Street Name"
                if (!Regex.IsMatch(address, @"^\d+\s+.+"))
                {
                    errorMsg += $"Supplier '{name}': Address must be 'HouseNumber Street Name'. Example: 131 Clare Road\n";
                    hasError = true;
                }

                // Email: basic email format
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    errorMsg += $"Supplier '{name}': Email format is incorrect. Example: test@gmail.com\n";
                    hasError = true;
                }
            }

            // 3. If validation failed, show error and undo changes
            if (hasError)
            {
                MessageBox.Show(errorMsg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.ist3bzDataSet.Supplier.RejectChanges(); // undo bad edits
                this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier); // refresh grid
                return;
            }

            // 4. If validation passed, save to SQL
            try
            {
                this.supplierTableAdapter1.Update(this.ist3bzDataSet.Supplier); // <-- use your TableAdapter name
                this.ist3bzDataSet.Supplier.AcceptChanges();

                MessageBox.Show("Supplier information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.supplierTableAdapter1.Fill(this.ist3bzDataSet.Supplier); // refresh grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating supplier: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form1());
            // Closing returns to the main menu (see Navigator.cs) instead of
            // creating another copy of it and leaving this one hidden.
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 helpPage = new Form6();
            helpPage.Show();
        }
    }
}

