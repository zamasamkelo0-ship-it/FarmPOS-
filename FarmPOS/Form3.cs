using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FarmPOS
{
    public partial class Form3 : BaseForm
    {
        string connString = @"Data Source=146.230.177.46\istn3;Initial Catalog=ist3bz;Integrated Security=False;User ID=ist3bz;Password=4emwbz";
        public Form3()
        {
            InitializeComponent();
            LoadCustomerData();
        }
        // Load data on form load
        private void LoadCustomerData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Customer", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private bool ValidateRow(DataGridViewRow row, out string errorMsg)
        {
            errorMsg = "";

            string typeID = row.Cells[1].Value?.ToString().Trim();
            string contact = row.Cells[2].Value?.ToString().Trim();
            string email = row.Cells[3].Value?.ToString().Trim();
            string street = row.Cells[4].Value?.ToString().Trim();
            string postal = row.Cells[5].Value?.ToString().Trim();
            string city = row.Cells[6].Value?.ToString().Trim();
            string company = row.Cells[7].Value?.ToString().Trim();
            string industry = row.Cells[8].Value?.ToString().Trim();
            string fname = row.Cells[9].Value?.ToString().Trim();
            string lname = row.Cells[13].Value?.ToString().Trim();
            string username = row.Cells[10].Value?.ToString().Trim();
            string password = row.Cells[11].Value?.ToString().Trim();
            string businessID = row.Cells[12].Value?.ToString().Trim();

            if (string.IsNullOrEmpty(typeID)) { errorMsg = "TypeID cannot be empty"; return false; }
            if (!int.TryParse(typeID, out _)) { errorMsg = "TypeID must be a number"; return false; }

            if (string.IsNullOrEmpty(contact)) { errorMsg = "Contact Number cannot be empty"; return false; }
            if (!Regex.IsMatch(contact, @"^\d{10}$")) { errorMsg = "Contact Number must be exactly 10 digits"; return false; }

            if (string.IsNullOrEmpty(email)) { errorMsg = "Email cannot be empty"; return false; }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { errorMsg = "Email format is invalid. Example: test@mail.com"; return false; }

            if (string.IsNullOrEmpty(street)) { errorMsg = "Street Name cannot be empty"; return false; }

            if (string.IsNullOrEmpty(postal)) { errorMsg = "Postal Code cannot be empty"; return false; }
            if (!Regex.IsMatch(postal, @"^\d{4}$")) { errorMsg = "Postal Code must be exactly 4 digits. Example: 4001"; return false; }

            if (string.IsNullOrEmpty(city)) { errorMsg = "City cannot be empty"; return false; }
            if (string.IsNullOrEmpty(company)) { errorMsg = "Company Name cannot be empty"; return false; }
            if (string.IsNullOrEmpty(industry)) { errorMsg = "Industry Type cannot be empty"; return false; }
            if (string.IsNullOrEmpty(fname)) { errorMsg = "First Name cannot be empty"; return false; }
            if (string.IsNullOrEmpty(lname)) { errorMsg = "Last Name cannot be empty"; return false; }
            if (string.IsNullOrEmpty(username)) { errorMsg = "Username cannot be empty"; return false; }
            if (string.IsNullOrEmpty(password)) { errorMsg = "Password cannot be empty"; return false; }
            if (string.IsNullOrEmpty(businessID)) { errorMsg = "Business ID cannot be empty"; return false; }

            return true;
        }



        private void button3_Click(object sender, EventArgs e)
        {
            // --- 1. GET VALUES FROM TEXTBOXES ---
            string contact = textBox2.Text.Trim();
            string email = textBox3.Text.Trim();
            string street = textBox4.Text.Trim();
            string city = textBox5.Text.Trim();
            string fName = textBox7.Text.Trim();
            string lName = textBox8.Text.Trim();

            // --- 2. VALIDATE ALL AT ONCE ---
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(contact))
                errors.Add("• Contact Number is required");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(contact, @"^0\d{9}$"))
                errors.Add("• Contact must be 10 digits starting with 0. e.g. 0311234567");

            if (string.IsNullOrWhiteSpace(email))
                errors.Add("• Email is required");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("• Email format is invalid");

            if (string.IsNullOrWhiteSpace(street))
                errors.Add("• Street Name is required");
            if (string.IsNullOrWhiteSpace(city))
                errors.Add("• City is required");
           
            if (string.IsNullOrWhiteSpace(fName))
                errors.Add("• First Name is required");
            if (string.IsNullOrWhiteSpace(lName))
                errors.Add("• Last Name is required");

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Fix these errors", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // STOP, don't add
            }

            // --- 3. ADD TO DATAGRIDVIEW AND DATABASE ---
            try
            {
                // Create a new row in your DataSet
                var newRow = this.ist3bzDataSet.Customer.NewRow();
                
                newRow["ContactNumber"] = contact;
                newRow["Email"] = email;
                newRow["StreetName"] = street;
                newRow["City"] = city;
                
                newRow["FName"] = fName;
                newRow["LName"] = lName;

                // Add row to the table - it will appear in DataGridView automatically
                this.ist3bzDataSet.Customer.Rows.Add(newRow);

                // Save to real SQL Server
                this.customerTableAdapter1.Update(this.ist3bzDataSet.Customer);

                // Refresh grid
                this.customerTableAdapter1.Fill(this.ist3bzDataSet.Customer);

                MessageBox.Show("You have succesfully added a new customer", "Customer added successfully!");

                // Clear textboxes
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                
                textBox7.Clear();
                textBox8.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.customerTableAdapter1.Fill(this.ist3bzDataSet.Customer);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form4());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Avoid header click
            if (e.RowIndex < 0) return;

            // If they click CustomerID column (column 0)
            if (e.ColumnIndex == 0)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);

                // THIS IS THE MISSING LINE - SAVE IT TO SESSION
                Session.CustomerID = id;

                MessageBox.Show("You have selected Customer ID: " + id, "Customer Selected");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            customerTableAdapter2.FillByFName(ist3bzDataSet.Customer, textBox1.Text);



        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connString = "Server=146.230.177.46\\istn3;Database=ist3bz;User Id=ist3bz;Password=4emwbz;"; // copy from your other queries
            string searchText = textBox1.Text.Trim();

            string query = "SELECT * " +
                           "FROM Customer " +
                           "WHERE FName LIKE @search";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", searchText + "%"); // % = contains

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt; // bind results
                if (dt.Rows.Count == 0)
                {
                    DialogResult result = MessageBox.Show(
                        "No customrer found that matches with: '" + searchText + "'",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Only run this if user clicks OK
                    if (result == DialogResult.OK)
                    {
                        textBox1.Clear(); // clear search textbox
                        this.customerTableAdapter1.Fill(this.ist3bzDataSet.Customer); // reload all data from DB
                    }
                }
            }
        }

        /// <summary>
        /// M4 consistency: reload customers from the database, so a customer who has just
        /// registered on the website (or edited their profile there) shows here.
        /// </summary>
        private void btnRefreshCustomers_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadCustomerData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 helpPage = new Form6();
            helpPage.Show();
        }
    }
}





