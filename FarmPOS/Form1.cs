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
    public partial class Form1 : BaseForm
    {
        public Form1()
        {
            InitializeComponent();
            CheckLoginStatus();

            // Re-apply the menu permissions every time the main menu comes back to
            // the front. Navigation now hides and re-shows this one menu instead of
            // creating new copies of it, and Form1_Load only ever runs once - so
            // without this the menu would still look logged-out after a successful
            // login. See Navigator.cs for why the navigation changed.
            this.Activated += Form1_Activated;
        }

        private void CheckLoginStatus()
        {
            // If user is logged in
            if (Session.StaffID != 0)
            {
                loginToolStripMenuItem.Enabled = false; // Disable Login
                logoutToolStripMenuItem.Enabled = true; // Enable Log out
                registerToolStripMenuItem.Enabled = true;
                placeOrderToolStripMenuItem.Enabled = true;
                manageInventoryToolStripMenuItem.Enabled = true;
                reportToolStripMenuItem.Enabled = true;
                reportsCentreToolStripMenuItem.Enabled = true; // Reports Centre (M4)
            }
            else // Not logged in
            {
                loginToolStripMenuItem.Enabled = true; // Enable Login
                logoutToolStripMenuItem.Enabled = false; // Disable Log out
                registerToolStripMenuItem.Enabled = false;
                placeOrderToolStripMenuItem.Enabled = false;
                manageInventoryToolStripMenuItem.Enabled = false;
                reportToolStripMenuItem.Enabled = false;
                reportsCentreToolStripMenuItem.Enabled = false; // Reports Centre (M4)
            }
        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Log out", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Session.StaffID = 0;
                Session.StaffName = null;

                // FIX: the role was previously left behind on log out. Because the
                // menu permissions are driven by Session.Role, a stale value meant
                // the next person to sign in could inherit the previous user's menu
                // access until they happened to have a role of their own. Clearing
                // the whole session on the way out is the correct behaviour and is
                // worth mentioning in the M3 security discussion.
                Session.Role = "";
                Session.CustomerID = 0;

                ApplyRolePermissions();

                Navigator.Open(this, new Form2());
            }
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form2());
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form3());
        }

        private void placeOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form4());
        }

        /// <summary>M4: website orders waiting for payment on collection.</summary>
        private void onlineOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new OnlineOrdersForm());
        }

        private void manageInventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form5());
        }

        /// <summary>
        /// M4 (lecturer feedback): reports have their own section. One "Reports" menu
        /// item opens the Reports Centre; the four old report menu items are hidden
        /// (kept in the code so their permission rules still apply if shown again).
        /// </summary>
        private void reportsCentreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new ReportsCentreForm());
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form_Report());
        }

        private void customerSalesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Customer_Report_Form());
        }

        /// <summary>Business intelligence report added for M3.</summary>
        private void stockReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Stock_Report_Form());
        }

        /// <summary>Business intelligence report added for M3.</summary>
        private void marginReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Margin_Report_Form());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyRolePermissions();
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            ApplyRolePermissions();
        }

        /// <summary>
        /// Decides which menu options this user may see.
        ///
        /// The existing rules are unchanged - the two new business intelligence
        /// reports simply follow the same Manager-only rule as the Customer Sales
        /// Report, so all four reports behave identically.
        /// </summary>
        private void ApplyRolePermissions()
        {
            // Check if user is logged in
            if (Session.StaffID == 0) // NOT LOGGED IN
            {
                loginToolStripMenuItem.Enabled = true;

                registerToolStripMenuItem.Enabled = false;
                placeOrderToolStripMenuItem.Enabled = false;
                onlineOrdersToolStripMenuItem.Enabled = false; // Online Orders (M4)
                manageInventoryToolStripMenuItem.Enabled = false;
                reportToolStripMenuItem.Enabled = false;
                reportsCentreToolStripMenuItem.Enabled = false; // Reports Centre (M4)
                logoutToolStripMenuItem.Enabled = false; // Log out disabled
                customerSalesReportToolStripMenuItem.Enabled = false; // Disable Customer Sales Report
                stockReportToolStripMenuItem.Enabled = false;
                marginReportToolStripMenuItem.Enabled = false;
            }
            else // LOGGED IN
            {
                loginToolStripMenuItem.Enabled = false;

                // CHECK ROLE FROM YOUR TABLE
                if (Session.Role == "Manager") // Machael Brown
                {
                    // ONLY reports + logout
                    registerToolStripMenuItem.Enabled = false; // Customer Information
                    placeOrderToolStripMenuItem.Enabled = false; // Place Order
                    onlineOrdersToolStripMenuItem.Enabled = false; // Online Orders (M4)
                    manageInventoryToolStripMenuItem.Enabled = false; // Manage Inventory
                    reportToolStripMenuItem.Enabled = true; // Product Report
                    reportsCentreToolStripMenuItem.Enabled = true; // Reports Centre (M4)
                    customerSalesReportToolStripMenuItem.Enabled = true; // Customer Sales Report
                    stockReportToolStripMenuItem.Enabled = true; // Stock & Reorder Report
                    marginReportToolStripMenuItem.Enabled = true; // Margin Report
                    logoutToolStripMenuItem.Enabled = true;
                }
                else if (Session.Role == "Administrator") // Josue
                {
                    // BOTH reports disabled, rest enabled
                    registerToolStripMenuItem.Enabled = true; // Customer Information
                    placeOrderToolStripMenuItem.Enabled = true;
                    onlineOrdersToolStripMenuItem.Enabled = true; // Online Orders (M4)
                    manageInventoryToolStripMenuItem.Enabled = true;
                    reportToolStripMenuItem.Enabled = false; // DISABLED for Admin
                    reportsCentreToolStripMenuItem.Enabled = false; // Reports Centre (M4)
                    customerSalesReportToolStripMenuItem.Enabled = false; // DISABLED for Admin
                    stockReportToolStripMenuItem.Enabled = false; // DISABLED for Admin
                    marginReportToolStripMenuItem.Enabled = false; // DISABLED for Admin
                    logoutToolStripMenuItem.Enabled = true;
                }
                else
                {
                    // M4: any other role (e.g. the "Online" staff record the website uses
                    // to stamp web orders) gets no screens - only Log Out.
                    registerToolStripMenuItem.Enabled = false;
                    placeOrderToolStripMenuItem.Enabled = false;
                    onlineOrdersToolStripMenuItem.Enabled = false; // Online Orders (M4)
                    manageInventoryToolStripMenuItem.Enabled = false;
                    reportToolStripMenuItem.Enabled = false;
                    reportsCentreToolStripMenuItem.Enabled = false; // Reports Centre (M4)
                    customerSalesReportToolStripMenuItem.Enabled = false;
                    stockReportToolStripMenuItem.Enabled = false;
                    marginReportToolStripMenuItem.Enabled = false;
                    logoutToolStripMenuItem.Enabled = true;
                }
            }
        
            UpdateOnlineOrdersCaption();
        }

        /// <summary>
        /// M4: shows how many website orders are waiting for the customer to pay,
        /// e.g. "Online Orders (3)", so staff notice them without opening the form.
        /// </summary>
        private void UpdateOnlineOrdersCaption()
        {
            onlineOrdersToolStripMenuItem.Text = "Online Orders";
            if (!onlineOrdersToolStripMenuItem.Enabled) return;
            try
            {
                // Short timeout: the menu must never freeze if the server is unreachable.
                var csb = new System.Data.SqlClient.SqlConnectionStringBuilder(Properties.Settings.Default.ist3bzConnectionString) { ConnectTimeout = 3 };
                using (var cn = new System.Data.SqlClient.SqlConnection(csb.ConnectionString))
                using (var cmd = new System.Data.SqlClient.SqlCommand(
                    "SELECT COUNT(DISTINCT OrderRef) FROM Sale WHERE OrderStatus = 'Awaiting payment'", cn))
                {
                    cn.Open();
                    int waiting = (int)cmd.ExecuteScalar();
                    if (waiting > 0) onlineOrdersToolStripMenuItem.Text = "Online Orders (" + waiting + ")";
                }
            }
            catch (Exception)
            {
                // Database unreachable, or the M4 setup script not run yet: plain caption.
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void helpPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Navigator.Open(this, new Form6());
        }
    }
}
