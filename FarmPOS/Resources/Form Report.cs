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
    public partial class Form_Report : BaseForm
    {
        public Form_Report()
        {
            InitializeComponent();
        }

        private void Form_Report_Load(object sender, EventArgs e)
        {
            // The database lives on a remote server, so a lost connection would
            // otherwise throw an unhandled exception and close the form. Catching
            // it keeps the application steady during the demonstration.
            try
            {
                this.saleItemTableAdapter.Fill(this.ist3bzDataSet11.SaleItem);
                this.productTableAdapter.Fill(this.ist3bzDataSet11.Product);
                this.saleTableAdapter.Fill(this.ist3bzDataSet11.Sale);
                // M4: only completed (Paid) sales - not web orders awaiting payment or cancelled.
                ReportData.KeepOnlyPaidSales(this.ist3bzDataSet11.Sale, this.ist3bzDataSet11.SaleItem);

                sales_Report1.SetDataSource(ist3bzDataSet11);

                Sales_Report rpt = new Sales_Report();
                rpt.SetDataSource(this.ist3bzDataSet11);
                crystalReportViewer1.ReportSource = rpt;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show(
                    "The Product Report could not be loaded because the system database " +
                    "could not be reached.\r\n\r\nCheck that you are on the campus " +
                    "network, then try again.\r\n\r\nDetail: " + ex.Message,
                    "Database unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The Product Report could not be loaded.\r\n\r\n" +
                                "Detail: " + ex.Message,
                                "Report error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void saleBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.saleBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ist3bzDataSet11);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Closing returns to the main menu (see Navigator.cs).
            this.Close();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
