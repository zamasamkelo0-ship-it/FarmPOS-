using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmPOS
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label3.Text = "CARD VALIDATION RULES\n\n" +
                "• Card Number: Must be 16 digits, numbers only, MaxLength 16\n" +
                "• CVV : Must be 3 digits, numbers only, MaxLength 3\n" +
                "• Expiry : Format MM/YY, Regex ^(0[1-9]|1[0-2])/\\d{2}$\n" +
                "• Expiry date must not be expired\n" +
                "• If invalid, show MessageBox and focus the field\n" +
                "• The Done button validates all before continuing with payment";
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label3.Text = "GETTING STARTED - ROBYN SUNRISE FARM POS\n\n" +
                "Welcome to Robyn Sunrise Farm POS. Follow the steps below to get started:\n\n" +
                            "1. Login with Admin username and password\n" +
                            "2. The system will open Main Menu\n" +
                            "3. From Main Menu you can select:\n" +
                            "   - Customer Information (Form3)\n" +
                            "   - Place order(Form5)\n" +
                            "   - Manage Inventory (Form4)\n\n" +
                            "4. When you are done, the logout tollstrip will be enabled you can log out";
        }
        

        private void button5_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO MAKE A PAYMENT \n\n" +
                "1. In Payment groupBox select Payment Method \n" +
                "2. IF CASH SELECTED:\n" +
                "  - Card Information groupBox is Disabled \n" +
                "   - Enter Amount in the Amount textBox\n" +
                "   - Amount textBox is empty - user must type amount\n" +
                "  - Amount textBox must be equal or greater than Order total\n" +
                "  - If amount is less than total, error message will be displayed\n" +
                "  - If amount is equal or greater than total, change will be calculated and displayed\n" +
                "3. IF CARD SELECTED:\n" +
                "   - Card Information groupBox is Enabled \n" +
                "   - Amount textbox you cannot type\n" +
                "   - Amount textBox auto fill total\n" +
                "4. Rule: Cannot fill card details if card payment method not selected";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO SELECT A CUSTOMER\n\n" +
               "1. Go to Form3 - Customer Information\n" +
               "2. Select customer from DataGrid\n" +
               "3. If customer not found, Fill in Customer information in required in the groupBox\n" +
               "4. All feilds are required when adding a new Customer\n" +
               "5. Click Add Customer  - customer will be added to list";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO PLACE AN ORDER\n\n" +
               "1. Open the Place order screen\n" +
               "2. Select product from DataGridView\n" +
               "3. Enter Quantity in the EnterQuantity column\n" +
               "4. Click 'Get Total' button\n" +
               "5. Total will show in the below textBox (ReadOnly)\n" +
               "6. Proceed to payment \n" +
               "7.Select payment method from the drop down list\n" +
               "8.Select delivery option from \n" +
               "9. Click Confirm Payment button\n" +
               "10. Order will be added to the database and a confirmation message will be displayed\n" +
               "11. If you want to print the receipt, click on the Print Receipt button"; 
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO PRINT RECEIPT\n\n" +
               "1. After selecting payment method and validating\n" +
               "2. Click Confirm Payment button\n" +
               "3. If payment valid, the  'Generate Receipt' button becomes Enabled\n" +
               "4. Click to generate receipt\n" +
               "5. Receipt shows: Total, Amount Paid, Change, Payment Method\n" +
               "6. You can go to the print icon at the top left to actually print it";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO MANAGE INVENTORY\n\n" +
                           "1. Go to Manage Inventory Form\n" +
                           "2. Search Inventory by full name or write ony the first letter\n" +
                           "3. To Update: Select row of that inventory in DataGridView,\n" +
                           "  - if new inventory bought : Type value of inventory in Increse inventory textBox, then Click UPDATE\n"+
                           "  - if inventory sold : Type value of inventory in Decrease inventory textBox, then click UPDATE\n" +
                           
                           "4. Then the stock reduces/increases ";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label3.Text = "HOW TO MANAGE SUPPLIER INFORMATION\n\n" +
    "1. Go to Supplier groupBox\n" +
    "2. Enter Supplier Name, Contact, Product Supplied\n" +
    "3. Click Add Supplier\n" +
    "4. Supplier list shows in DataGridView\n" +
    "5. You can link supplier to inventory items";

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
