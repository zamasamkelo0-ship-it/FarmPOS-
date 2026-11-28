using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmPOS
{
    public partial class Form2 : BaseForm
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            textBox2.UseSystemPasswordChar = false;
            button3.Enabled = false;
            button4.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            button4.Enabled = false;
            button3.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=146.230.177.46\istn3;Initial Catalog=ist3bz;Integrated Security=False;User ID=ist3bz;Password=4emwbz";
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter Username and Password", "Credentials Required" );
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // CHANGE 1: Select the actual data, not just COUNT
                string query = "SELECT StaffID, StaffName, Role FROM Staff WHERE Username=@Username AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                 con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read()) // LOGIN SUCCESS
                {
                    Session.StaffID = Convert.ToInt32(reader["StaffID"]);
                    Session.StaffName = reader["StaffName"].ToString();
                    Session.Role = reader["Role"].ToString(); // Now works because Role is in SELECT

                    MessageBox.Show("Welcome " + Session.StaffName + "", "Login Successful");
                    reader.Close();

                    // Closing this form brings the ONE main menu back (see Navigator.cs).
                    // Form1 re-applies the role permissions when it is re-activated,
                    // so the menu reflects the account that just signed in.
                    this.Close();
                }
                else // LOGIN FAILED
                {
                    MessageBox.Show("Please enter the correct username or password","Incorrect username or password");
                    textBox2.Clear();
                    textBox1.Clear();
                }
            }
        }
    }
    }

