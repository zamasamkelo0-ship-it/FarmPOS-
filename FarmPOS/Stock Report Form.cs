using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// BUSINESS INTELLIGENCE REPORT - STOCK
    ///
    /// For each product: how many are left (On Hand), how many sold in the chosen
    /// period (Sold), and a Status:
    ///
    ///     OUT OF STOCK - none left
    ///     LOW          - fewer left than we sold in the period, so if the next
    ///                    period sells like this one we will run out
    ///     OK           - otherwise
    ///
    /// Decision it supports: what to reorder.
    ///
    /// Sold counts sales from BOTH the till and the website, because both write the
    /// same SaleItem rows - the M4 consistency requirement.
    /// </summary>
    public partial class Stock_Report_Form : BaseForm
    {
        private DataTable _data;

        /// <summary>The product currently picked in the chart or the table, if any.</summary>
        private int? _selectedProductId;

        /// <summary>Stops the chart and table re-triggering each other while syncing.</summary>
        private bool _syncing;

        private static readonly ChartMetric[] Metrics =
        {
            new ChartMetric {
                Caption = "Quantity on Hand", Column = "QuantityOnHand", Unit = "units",
                LowestFirst = true,   // the products closest to running out at the top
                ReadingHint = "Products closest to running out at the top. Red = out of stock, amber = low." },
            new ChartMetric {
                Caption = "Units Sold", Column = "UnitsSold", Unit = "units",
                ReadingHint = "Best-selling products at the top." }
        };

        public Stock_Report_Form()
        {
            InitializeComponent();

            ReportChart.Configure(chartReport);

            cboMetric.Items.AddRange(Metrics);
            cboMetric.SelectedIndex = 0;   // Days of Cover - the decision this report exists for
        }

        private void Stock_Report_Form_Load(object sender, EventArgs e)
        {
            // Default to the last 90 days - long enough for a usage rate to mean
            // something, short enough to reflect how the farm is trading now.
            dtpFrom.Value = DateTime.Today.AddDays(-90);
            dtpTo.Value = DateTime.Today;

            LoadReport();
        }

        /// <summary>
        /// Split the screen roughly in half once the form has its final (maximised)
        /// size. Doing this in Load is too early - the window has not been sized yet.
        /// </summary>
        private void Stock_Report_Form_Shown(object sender, EventArgs e)
        {
            try
            {
                int target = (int)(splitMain.Height * 0.52);
                if (target > splitMain.Panel1MinSize &&
                    target < splitMain.Height - splitMain.Panel2MinSize)
                {
                    splitMain.SplitterDistance = target;
                }
            }
            catch (Exception)
            {
                // Window too small to split nicely - the designer default is fine.
            }
        }

        // ================================================================
        //  Date range
        // ================================================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnLast30_Click(object sender, EventArgs e)
        {
            SetRange(DateTime.Today.AddDays(-30), DateTime.Today);
        }

        private void btnLast90_Click(object sender, EventArgs e)
        {
            SetRange(DateTime.Today.AddDays(-90), DateTime.Today);
        }

        private void btnThisYear_Click(object sender, EventArgs e)
        {
            SetRange(new DateTime(DateTime.Today.Year, 1, 1), DateTime.Today);
        }

        private void SetRange(DateTime from, DateTime to)
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
            LoadReport();
        }

        // ================================================================
        //  Load
        // ================================================================

        /// <summary>
        /// Fetches the data, fills the table, draws the chart, works out the
        /// summary, and hands the same table to Crystal.
        ///
        /// Everything that touches the database is inside the try/catch. The SQL
        /// server is remote, so a dropped connection must produce a calm message
        /// rather than an unhandled exception in the middle of a presentation.
        /// </summary>
        private void LoadReport()
        {
            Cursor = Cursors.WaitCursor;
            lblStatus.Text = "Loading...";

            try
            {
                if (dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    MessageBox.Show("The 'From' date cannot be after the 'To' date.",
                                    "Check the dates",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _data = ReportData.GetStockMovement(dtpFrom.Value, dtpTo.Value);
                _selectedProductId = null;

                _syncing = true;
                dgvReport.DataSource = _data;
                FormatGrid();
                dgvReport.ClearSelection();
                dgvReport.CurrentCell = null;   // no bar outlined until the user picks one
                _syncing = false;

                PlotChart();
                BuildSummary();
                AttachCrystal();

                lblStatus.Text = string.Format(ReportChart.ZA,
                    "{0} product lines  |  {1:d} to {2:d}  |  generated {3:g}",
                    _data.Rows.Count, dtpFrom.Value, dtpTo.Value, DateTime.Now);
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                lblStatus.Text = "Could not reach the database.";
                MessageBox.Show(
                    "The report could not be generated because the system database " +
                    "could not be reached.\r\n\r\nCheck that you are on the campus " +
                    "network, then try again.\r\n\r\nDetail: " + ex.Message,
                    "Database unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "The report could not be generated.";
                MessageBox.Show("An unexpected problem occurred while building the " +
                                "report.\r\n\r\nDetail: " + ex.Message,
                                "Report error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _syncing = false;
                Cursor = Cursors.Default;
            }
        }

        // ================================================================
        //  Chart
        // ================================================================

        private ChartMetric CurrentMetric
        {
            get { return cboMetric.SelectedItem as ChartMetric ?? Metrics[0]; }
        }

        private void cboMetric_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_data != null) PlotChart();
        }

        private void PlotChart()
        {
            if (_data == null) return;

            ChartMetric metric = CurrentMetric;
            string title = string.Format(ReportChart.ZA, "{0} by product  ·  {1:d MMM yyyy} to {2:d MMM yyyy}",
                                         metric.Caption, dtpFrom.Value, dtpTo.Value);

            // Bars coloured by status. LOW and OUT OF STOCK bars also carry a
            // permanent label, because a nearly-empty product has a very short bar.
            ReportChart.Plot(chartReport, _data, metric, title,
                row => ReportChart.StatusColour(Convert.ToString(row["Status"])),
                row => "Status: " + Convert.ToString(row["Status"]),
                row => Convert.ToString(row["Status"]) == "OK" ? null : Convert.ToString(row["Status"]));

            List<string> statuses = new List<string>();
            foreach (DataRow r in _data.Rows) statuses.Add(Convert.ToString(r["Status"]));
            ReportChart.ShowStatusLegend(chartReport, statuses);

            ReportChart.Highlight(chartReport, metric, _selectedProductId);
        }

        /// <summary>Hand cursor over bars, so it is obvious they can be clicked.</summary>
        private void chartReport_MouseMove(object sender, MouseEventArgs e)
        {
            chartReport.Cursor = ReportChart.ProductIdAt(chartReport, e.X, e.Y).HasValue
                ? Cursors.Hand
                : Cursors.Default;
        }

        /// <summary>Click a bar: outline it, label it, and select its row in the table.</summary>
        private void chartReport_MouseClick(object sender, MouseEventArgs e)
        {
            int? productId = ReportChart.ProductIdAt(chartReport, e.X, e.Y);
            if (!productId.HasValue) return;

            _selectedProductId = productId;
            ReportChart.Highlight(chartReport, CurrentMetric, productId);
            SelectGridRow(productId.Value);
        }

        /// <summary>Select a row in the table: outline and label its bar.</summary>
        private void dgvReport_SelectionChanged(object sender, EventArgs e)
        {
            if (_syncing || dgvReport.SelectedRows.Count == 0) return;

            object id = dgvReport.SelectedRows[0].Cells["ProductID"].Value;
            if (id == null || id == DBNull.Value) return;

            _selectedProductId = Convert.ToInt32(id);
            ReportChart.Highlight(chartReport, CurrentMetric, _selectedProductId);
        }

        private void SelectGridRow(int productId)
        {
            _syncing = true;
            try
            {
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ProductID"].Value) != productId) continue;

                    dgvReport.ClearSelection();
                    row.Selected = true;
                    dgvReport.CurrentCell = row.Cells["ProductName"];
                    if (!row.Displayed) dgvReport.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private void btnSaveChart_Click(object sender, EventArgs e)
        {
            ReportChart.SaveAsPng(chartReport, "Stock - " + CurrentMetric.Caption, this);
        }

        // ================================================================
        //  Table
        // ================================================================

        /// <summary>Readable headers and colour-coded status rows.</summary>
        private void FormatGrid()
        {
            SetHeader("ProductID", "ID", 50);
            SetHeader("ProductName", "Product", 220);
            SetHeader("QuantityOnHand", "On Hand", 90);
            SetHeader("UnitsSold", "Sold", 90);
            SetHeader("Status", "Status", 130);

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                // Colour shows urgency; the Status text says the same in words.
                string status = Convert.ToString(row.Cells["Status"].Value);
                if (status == "OUT OF STOCK")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(250, 220, 215);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(120, 30, 20);
                }
                else if (status == "LOW")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(253, 243, 214);
                }
            }
        }

        /// <summary>
        /// Sets a column's caption, width and format. "C2" columns are shown as
        /// South African Rand (R 1 234,56) regardless of the PC's regional settings.
        /// </summary>
        private void SetHeader(string column, string caption, int width, string format = null)
        {
            if (!dgvReport.Columns.Contains(column)) return;

            DataGridViewColumn c = dgvReport.Columns[column];
            c.HeaderText = caption;
            c.Width = width;

            if (format != null)
            {
                c.DefaultCellStyle.Format = format;
                c.DefaultCellStyle.FormatProvider = ReportChart.ZA;
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else if (c.ValueType == typeof(int))
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // ================================================================
        //  Summary
        // ================================================================

        /// <summary>The line under the table names the decision, not just the totals.</summary>
        private void BuildSummary()
        {
            int outOfStock = 0, low = 0, unitsSold = 0;

            foreach (DataRow r in _data.Rows)
            {
                string status = Convert.ToString(r["Status"]);
                if (status == "OUT OF STOCK") outOfStock++;
                if (status == "LOW") low++;
                unitsSold += Convert.ToInt32(r["UnitsSold"]);
            }

            lblSummary.Text = string.Format(ReportChart.ZA,
                "{0} out of stock   |   {1} low   |   {2:N0} units sold in this period (till + website)",
                outOfStock, low, unitsSold);

            lblAction.Text = (outOfStock + low) > 0
                ? "Action: reorder the OUT OF STOCK and LOW products. LOW means we have fewer left than we " +
                  "sold in this period, so if the next period sells the same, we run out."
                : "Action: nothing to reorder - every product has at least as many left as we sold in this period.";
        }

        // ================================================================
        //  Crystal, export, navigation
        // ================================================================

        /// <summary>
        /// Hands the same DataTable to Crystal. If the .rpt layout cannot be loaded,
        /// the tab explains what to do instead of throwing.
        /// </summary>
        private void AttachCrystal()
        {
            string message;
            bool ok = CrystalSlot.TryAttach(crvReport, "Stock_Report", _data, out message);

            crvReport.Visible = ok;
            lblCrystalHint.Visible = !ok;
            if (!ok) lblCrystalHint.Text = message;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_data == null || _data.Rows.Count == 0)
            {
                MessageBox.Show("There is nothing to export yet. Generate the report first.",
                                "Nothing to export",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = "Stock Movement and Reorder " + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(dlg.FileName, ToCsv(_data), Encoding.UTF8);
                    lblStatus.Text = "Exported to " + dlg.FileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The file could not be saved.\r\n\r\n" + ex.Message,
                                    "Export failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>Comma separated values, with quotes doubled so text is safe.</summary>
        private static string ToCsv(DataTable table)
        {
            StringBuilder sb = new StringBuilder();

            for (int c = 0; c < table.Columns.Count; c++)
            {
                if (c > 0) sb.Append(',');
                sb.Append(table.Columns[c].ColumnName);
            }
            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(',');
                    string value = Convert.ToString(row[c], System.Globalization.CultureInfo.InvariantCulture);
                    if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                        value = "\"" + value.Replace("\"", "\"\"") + "\"";
                    sb.Append(value);
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Navigator re-shows the main menu when this form closes.
            this.Close();
        }
    }
}
