using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// BUSINESS INTELLIGENCE REPORT - PROFIT BY PRODUCT
    ///
    /// For each product: Cost, Price, how many sold in the period (Sold), what
    /// customers paid (Revenue), and what the farm made on them (Profit).
    ///
    ///     Profit = Revenue - (Cost x Sold)
    ///
    /// Most profitable product first. Decision it supports: which products are
    /// worth stocking more of, and which earn very little.
    ///
    /// Sold and Revenue include sales from BOTH the till and the website.
    /// </summary>
    public partial class Margin_Report_Form : BaseForm
    {
        private DataTable _data;
        private int? _selectedProductId;
        private bool _syncing;

        private static readonly ChartMetric[] Metrics =
        {
            new ChartMetric {
                Caption = "Profit", Column = "Profit", IsMoney = true,
                ReadingHint = "What each product made the farm in this period, most profitable at the top." },
            new ChartMetric {
                Caption = "Revenue", Column = "Revenue", IsMoney = true,
                ReadingHint = "What customers paid. Compare with Profit: the biggest seller is not always the biggest earner." },
            new ChartMetric {
                Caption = "Units Sold", Column = "UnitsSold", Unit = "units",
                ReadingHint = "Best-selling products at the top." }
        };

        public Margin_Report_Form()
        {
            InitializeComponent();

            ReportChart.Configure(chartReport);

            cboMetric.Items.AddRange(Metrics);
            cboMetric.SelectedIndex = 0;   // Gross Profit - the decision this report exists for
        }

        private void Margin_Report_Form_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-90);
            dtpTo.Value = DateTime.Today;

            LoadReport();
        }

        /// <summary>Split the screen once the form has its final (maximised) size.</summary>
        private void Margin_Report_Form_Shown(object sender, EventArgs e)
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
        /// All database work is inside the try/catch. The SQL server is remote, so
        /// a lost connection must produce a readable message rather than an
        /// unhandled exception in the middle of a presentation.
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

                _data = ReportData.GetMarginByProduct(dtpFrom.Value, dtpTo.Value);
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

        /// <summary>
        /// One colour for every bar. There is no status to encode on this report,
        /// and colouring the bars by rank would add colour without adding meaning.
        /// </summary>
        private void PlotChart()
        {
            if (_data == null) return;

            ChartMetric metric = CurrentMetric;
            string title = string.Format(ReportChart.ZA, "{0} by product  ·  {1:d MMM yyyy} to {2:d MMM yyyy}",
                                         metric.Caption, dtpFrom.Value, dtpTo.Value);

            ReportChart.Plot(chartReport, _data, metric, title,
                null,
                row => "Cost " + Convert.ToDecimal(row["CostPrice"]).ToString("C2", ReportChart.ZA) +
                       "  ·  Price " + Convert.ToDecimal(row["Price"]).ToString("C2", ReportChart.ZA),
                null);

            ReportChart.HideLegend(chartReport);
            ReportChart.Highlight(chartReport, metric, _selectedProductId);
        }

        private void chartReport_MouseMove(object sender, MouseEventArgs e)
        {
            chartReport.Cursor = ReportChart.ProductIdAt(chartReport, e.X, e.Y).HasValue
                ? Cursors.Hand
                : Cursors.Default;
        }

        private void chartReport_MouseClick(object sender, MouseEventArgs e)
        {
            int? productId = ReportChart.ProductIdAt(chartReport, e.X, e.Y);
            if (!productId.HasValue) return;

            _selectedProductId = productId;
            ReportChart.Highlight(chartReport, CurrentMetric, productId);
            SelectGridRow(productId.Value);
        }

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
            ReportChart.SaveAsPng(chartReport, "Profit - " + CurrentMetric.Caption, this);
        }

        // ================================================================
        //  Table
        // ================================================================

        private void FormatGrid()
        {
            SetHeader("ProductID", "ID", 50);
            SetHeader("ProductName", "Product", 220);
            SetHeader("CostPrice", "Cost", 100, "C2");
            SetHeader("Price", "Price", 100, "C2");
            SetHeader("UnitsSold", "Sold", 80);
            SetHeader("Revenue", "Revenue", 120, "C2");
            SetHeader("Profit", "Profit", 120, "C2");

            for (int i = 0; i < dgvReport.Rows.Count; i++)
            {
                DataGridViewRow row = dgvReport.Rows[i];

                if (Convert.ToInt32(row.Cells["UnitsSold"].Value) == 0)
                {
                    // Sold nothing this period: greyed, and Sold = 0 says why.
                    row.DefaultCellStyle.BackColor = Color.FromArgb(238, 238, 238);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90);
                }
                else if (i < 3)
                {
                    // Rows are already sorted by profit - the top three earners.
                    row.DefaultCellStyle.BackColor = Color.FromArgb(223, 237, 214);
                }

                row.Cells["Profit"].Style.Font = new Font(dgvReport.Font, FontStyle.Bold);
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

        /// <summary>Names the decision, rather than restating the table.</summary>
        private void BuildSummary()
        {
            decimal revenue = 0m, profit = 0m;
            int notSelling = 0;

            foreach (DataRow r in _data.Rows)
            {
                revenue += Convert.ToDecimal(r["Revenue"]);
                profit += Convert.ToDecimal(r["Profit"]);
                if (Convert.ToInt32(r["UnitsSold"]) == 0) notSelling++;
            }

            string top = _data.Rows.Count > 0 ? Convert.ToString(_data.Rows[0]["ProductName"]) : "-";

            lblSummary.Text = string.Format(ReportChart.ZA,
                "Revenue {0:C2}   |   Profit {1:C2}   |   Most profitable: {2}   (till + website)",
                revenue, profit, top);

            lblAction.Text = notSelling > 0
                ? "Action: " + notSelling + " product(s) sold nothing in this period - check whether they are " +
                  "seasonal, priced wrong, or worth keeping. Profit = Revenue - (Cost x Sold)."
                : "Action: stock more of the top earners; look at the bottom of the list for products that " +
                  "earn very little. Profit = Revenue - (Cost x Sold).";
        }

        // ================================================================
        //  Crystal, export, navigation
        // ================================================================

        private void AttachCrystal()
        {
            string message;
            bool ok = CrystalSlot.TryAttach(crvReport, "Margin_Report", _data, out message);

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
                dlg.FileName = "Margin by Product Line " + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";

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

        /// <summary>
        /// Comma separated values. Numbers are written with a full stop as the
        /// decimal mark (invariant culture) so Excel and other tools read them
        /// correctly - a South African "1 500,00" would otherwise split the column.
        /// </summary>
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
            this.Close();
        }
    }
}
