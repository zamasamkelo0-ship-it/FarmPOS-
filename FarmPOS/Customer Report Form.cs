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
    public partial class Customer_Report_Form : BaseForm
    {
        public Customer_Report_Form()
        {
            InitializeComponent();
        }

        private void Customer_Report_Form_Load(object sender, EventArgs e)
        {
            // The database lives on a remote server, so a lost connection would
            // otherwise throw an unhandled exception and close the form. Catching
            // it keeps the application steady during the demonstration.
            try
            {
                this.saleTableAdapter.Fill(this.ist3bzDataSet11.Sale);
                this.customerTableAdapter.Fill(this.ist3bzDataSet11.Customer);
                // M4: only completed (Paid) sales - not web orders awaiting payment or cancelled.
                ReportData.KeepOnlyPaidSales(this.ist3bzDataSet11.Sale, null);

                Customer_Report rpt = new Customer_Report();
                rpt.SetDataSource(ist3bzDataSet11);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show(
                    "The Customer Sales Report could not be loaded because the system " +
                    "database could not be reached.\r\n\r\nCheck that you are on the " +
                    "campus network, then try again.\r\n\r\nDetail: " + ex.Message,
                    "Database unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The Customer Sales Report could not be loaded.\r\n\r\n" +
                                "Detail: " + ex.Message,
                                "Report error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Closing returns to the main menu (see Navigator.cs).
            this.Close();
        }
    }
}
