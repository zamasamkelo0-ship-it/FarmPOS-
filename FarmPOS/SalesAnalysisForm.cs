using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FarmPOS
{
    /// <summary>
    /// M4 (lecturer feedback): five simple, live graphs on one screen.
    ///
    ///   1. Website vs till sales over time   (two lines)
    ///   2. Revenue and profit per month      (two lines)
    ///   3. How customers pay                 (doughnut)
    ///   4. Top 5 customers by spend          (bars)
    ///   5. Busiest days of the week          (bars)
    ///
    /// Pick a period (Last 30 / 90 days, This year, or your own dates) and every
    /// graph and the four totals at the top redraw from the database. Hover over
    /// any point or bar to see its exact value.
    ///
    /// The figures come from SalesAnalysisData.cs, which uses the same SQL as the
    /// website's Admin > Reports page, so both systems always agree.
    ///
    /// The screen is built in code (no designer file) so that each graph is set up
    /// by one short, readable method.
    /// </summary>
    public class SalesAnalysisForm : BaseForm
    {
        // Robyn Sunrise colours (same as the Stock and Profit reports)
        private static readonly Color HeaderGreen = Color.FromArgb(43, 74, 28);
        private static readonly Color Gold = Color.FromArgb(227, 199, 106);
        private static readonly Color Cream = Color.FromArgb(242, 236, 221);
        private static readonly Color Paper = Color.FromArgb(250, 247, 239);
        private static readonly Color Ink = Color.FromArgb(34, 48, 26);
        private static readonly Color Muted = Color.FromArgb(107, 117, 102);
        private static readonly Color GridLine = Color.FromArgb(232, 228, 216);

        // Series colours: never more than two per graph, and each graph also names
        // its series in a legend, so colour is never the only clue.
        private static readonly Color TillColour = Color.FromArgb(63, 107, 41);      // field green
        private static readonly Color WebColour = Color.FromArgb(196, 120, 22);      // harvest orange
        private static readonly Color RevenueColour = Color.FromArgb(63, 107, 41);
        private static readonly Color ProfitColour = Color.FromArgb(196, 120, 22);
        private static readonly Color[] PieColours =
        {
            Color.FromArgb(63, 107, 41),   // Cash
            Color.FromArgb(196, 120, 22),  // Card
            Color.FromArgb(46, 104, 150),  // EFT
            Color.FromArgb(150, 150, 140)  // Other
        };

        private readonly DateTimePicker dtpFrom = new DateTimePicker();
        private readonly DateTimePicker dtpTo = new DateTimePicker();
        private readonly Label lblStatus = new Label();
        private readonly Label[] kpiValue = new Label[4];
        private readonly Label[] kpiNote = new Label[4];

        private Chart chartChannel, chartMonthly, chartPayment, chartCustomers, chartDays;

        public SalesAnalysisForm()
        {
            Text = "Robyn Sunrise - Sales Analysis";
            BackColor = Cream;
            Font = new Font("Segoe UI", 9F);
            BuildScreen();

            // Default: this year so far.
            dtpFrom.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpTo.Value = DateTime.Today;
            Shown += (s, e) => LoadAll();
        }

        // ================================================================
        //  LAYOUT
        // ================================================================

        private void BuildScreen()
        {
            // ---- header -------------------------------------------------
            Panel header = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = HeaderGreen };
            header.Controls.Add(new Label
            {
                Text = "Sales Analysis",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 6)
            });
            header.Controls.Add(new Label
            {
                Text = "Five live graphs from the farm till AND the website.  Money counts PAID sales only; cancelled orders never count.  Hover over a point to see its value.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(18, 38)
            });

            // ---- filter bar ---------------------------------------------
            FlowLayoutPanel filter = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Paper,
                Padding = new Padding(12, 9, 12, 6),
                WrapContents = false
            };
            dtpFrom.Format = DateTimePickerFormat.Custom; dtpFrom.CustomFormat = "dd MMM yyyy"; dtpFrom.Width = 120;
            dtpTo.Format = DateTimePickerFormat.Custom; dtpTo.CustomFormat = "dd MMM yyyy"; dtpTo.Width = 120;
            filter.Controls.Add(FilterLabel("From"));
            filter.Controls.Add(dtpFrom);
            filter.Controls.Add(FilterLabel("To"));
            filter.Controls.Add(dtpTo);
            filter.Controls.Add(FilterButton("Show", 70, (s, e) => LoadAll(), true));
            filter.Controls.Add(Spacer(16));
            filter.Controls.Add(FilterButton("Last 30 days", 95, (s, e) => Preset(DateTime.Today.AddDays(-29)), false));
            filter.Controls.Add(FilterButton("Last 90 days", 95, (s, e) => Preset(DateTime.Today.AddDays(-89)), false));
            filter.Controls.Add(FilterButton("This year", 85, (s, e) => Preset(new DateTime(DateTime.Today.Year, 1, 1)), false));
            filter.Controls.Add(Spacer(16));
            filter.Controls.Add(FilterButton("Back to Reports", 115, (s, e) => Close(), false));
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Muted;
            lblStatus.Margin = new Padding(14, 6, 0, 0);
            filter.Controls.Add(lblStatus);

            // ---- four totals --------------------------------------------
            TableLayoutPanel kpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 74,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(8, 8, 8, 0),
                BackColor = Cream
            };
            string[] captions = { "PAID REVENUE", "PROFIT", "WEBSITE SHARE OF REVENUE", "ORDERS (EXCL. CANCELLED)" };
            for (int i = 0; i < 4; i++)
            {
                kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                Panel tile = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6, 0, 6, 0) };
                tile.Controls.Add(new Label { Text = captions[i], Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = Muted, AutoSize = true, Location = new Point(10, 6) });
                kpiValue[i] = new Label { Text = "-", Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(8, 22) };
                kpiNote[i] = new Label { Text = "", Font = new Font("Segoe UI", 7.5F), ForeColor = Muted, AutoSize = true, Location = new Point(10, 48) };
                tile.Controls.Add(kpiValue[i]);
                tile.Controls.Add(kpiNote[i]);
                kpis.Controls.Add(tile, i, 0);
            }

            // ---- the five graphs: 3 columns x 2 rows ---------------------
            //   [ 1 Website vs till (2 columns wide) ][ 3 Payment ]
            //   [ 2 Revenue & profit ][ 4 Top 5 ][ 5 Busiest days ]
            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(8),
                BackColor = Cream
            };
            for (int c = 0; c < 3; c++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            chartChannel = NewChart("1. Website vs farm till sales", "Paid revenue per period - is the website growing?");
            chartMonthly = NewChart("2. Revenue and profit per month", "Profit = (price sold at - cost price) x quantity");
            chartPayment = NewChart("3. How customers pay", "Share of paid revenue by payment method");
            chartCustomers = NewChart("4. Top 5 customers", "Who spent the most (paid) in this period");
            chartDays = NewChart("5. Busiest days of the week", "Number of orders on each weekday - plan staff and stock");

            grid.Controls.Add(chartChannel, 0, 0);
            grid.SetColumnSpan(chartChannel, 2);
            grid.Controls.Add(chartPayment, 2, 0);
            grid.Controls.Add(chartMonthly, 0, 1);
            grid.Controls.Add(chartCustomers, 1, 1);
            grid.Controls.Add(chartDays, 2, 1);

            // Docked controls: the LAST one added is laid out first, so add top-down in reverse.
            Controls.Add(grid);
            Controls.Add(kpis);
            Controls.Add(filter);
            Controls.Add(header);
        }

        private static Label FilterLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(6, 6, 4, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        }

        private static Control Spacer(int width) { return new Panel { Width = width, Height = 1 }; }

        private static Button FilterButton(string text, int width, EventHandler click, bool primary)
        {
            Button b = new Button { Text = text, Width = width, Height = 27, Margin = new Padding(4, 0, 4, 0) };
            if (primary)
            {
                b.BackColor = Color.FromArgb(63, 107, 41);
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            b.Click += click;
            return b;
        }

        /// <summary>A blank chart with the house style: title, one-line hint, light grid, no 3D.</summary>
        private Chart NewChart(string title, string hint)
        {
            Chart ch = new Chart { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6) };

            ch.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Ink) { Alignment = ContentAlignment.TopLeft });
            ch.Titles.Add(new Title(hint, Docking.Top, new Font("Segoe UI", 8F, FontStyle.Italic), Muted) { Alignment = ContentAlignment.TopLeft });

            ChartArea a = new ChartArea("Main") { BackColor = Color.White };
            foreach (Axis ax in new[] { a.AxisX, a.AxisY })
            {
                ax.LineColor = GridLine;
                ax.MajorGrid.LineColor = GridLine;
                ax.MajorTickMark.LineColor = GridLine;
                ax.LabelStyle.Font = new Font("Segoe UI", 7.5F);
                ax.LabelStyle.ForeColor = Muted;
            }
            a.AxisX.MajorGrid.Enabled = false;
            a.AxisX.Interval = 1;
            a.AxisX.IsMarginVisible = true;
            ch.ChartAreas.Add(a);

            ch.Legends.Add(new Legend("Key")
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Far,
                Font = new Font("Segoe UI", 8F),
                BackColor = Color.Transparent
            });
            return ch;
        }

        // ================================================================
        //  LOADING
        // ================================================================

        private void Preset(DateTime from)
        {
            dtpFrom.Value = from;
            dtpTo.Value = DateTime.Today;
            LoadAll();
        }

        private void LoadAll()
        {
            DateTime from = dtpFrom.Value.Date, to = dtpTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("The 'From' date must be on or before the 'To' date.", "Sales Analysis",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor = Cursors.WaitCursor;
            lblStatus.Text = "Loading...";
            Application.DoEvents();
            try
            {
                DataTable channel = SalesAnalysisData.WebsiteVsTill(from, to);
                DataTable monthly = SalesAnalysisData.MonthlyRevenueProfit(from, to);
                DataTable payment = SalesAnalysisData.PaymentMethods(from, to);
                DataTable top = SalesAnalysisData.TopCustomers(from, to);
                DataTable days = SalesAnalysisData.BusiestDays(from, to);

                DrawChannel(channel);
                DrawMonthly(monthly);
                DrawPayment(payment);
                DrawTopCustomers(top);
                DrawDays(days);
                FillTotals(channel, monthly, days);

                lblStatus.Text = string.Format(ReportChart.ZA, "{0:dd MMM yyyy} to {1:dd MMM yyyy}  -  updated {2:HH:mm}", from, to, DateTime.Now);
            }
            catch (SqlException ex)
            {
                lblStatus.Text = "Could not load.";
                MessageBox.Show("The sales figures could not be loaded from the database.\r\n\r\n" + ex.Message,
                                "Sales Analysis", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FillTotals(DataTable channel, DataTable monthly, DataTable days)
        {
            decimal web = 0, till = 0, profit = 0;
            int orders = 0;
            foreach (DataRow r in channel.Rows) { web += (decimal)r[SalesAnalysisData.Website]; till += (decimal)r[SalesAnalysisData.Till]; }
            foreach (DataRow r in monthly.Rows) profit += (decimal)r["Profit"];
            foreach (DataRow r in days.Rows) orders += (int)r["Orders"];
            decimal revenue = web + till;

            kpiValue[0].Text = revenue.ToString("C0", ReportChart.ZA);
            kpiNote[0].Text = "Till " + till.ToString("C0", ReportChart.ZA) + "  -  Website " + web.ToString("C0", ReportChart.ZA);
            kpiValue[1].Text = profit.ToString("C0", ReportChart.ZA);
            kpiNote[1].Text = revenue > 0 ? "Margin " + (profit / revenue).ToString("P0", ReportChart.ZA) : "No paid sales";
            kpiValue[2].Text = revenue > 0 ? (web / revenue).ToString("P0", ReportChart.ZA) : "-";
            kpiNote[2].Text = "of paid revenue came through the website";
            kpiValue[3].Text = orders.ToString("N0", ReportChart.ZA);
            kpiNote[3].Text = "till sales + web orders";
        }

        private static Series NewSeries(string name, SeriesChartType type, Color colour)
        {
            return new Series(name)
            {
                ChartType = type,
                ChartArea = "Main",
                Legend = "Key",
                Color = colour,
                BorderWidth = 3,
                Font = new Font("Segoe UI", 7.5F)
            };
        }

        private static void Reset(Chart ch)
        {
            ch.Series.Clear();
            ch.ChartAreas[0].AxisY.LabelStyle.Format = "";
        }

        /// <summary>Shows a grey "no sales in this period" note instead of an empty frame.</summary>
        private static void EmptyNote(Chart ch, bool empty)
        {
            const string tag = "empty";
            Title t = ch.Titles.FindByName(tag);
            if (empty && t == null)
                ch.Titles.Add(new Title("No sales in this period", Docking.Bottom, new Font("Segoe UI", 9F), Color.Gray) { Name = tag });
            else if (!empty && t != null)
                ch.Titles.Remove(t);
        }

        private static string Money(decimal v) { return v.ToString("C2", ReportChart.ZA); }

        // ---- 1. Website vs till -------------------------------------------
        private void DrawChannel(DataTable t)
        {
            Reset(chartChannel);
            Series till = NewSeries(SalesAnalysisData.Till, SeriesChartType.Line, TillColour);
            Series web = NewSeries(SalesAnalysisData.Website, SeriesChartType.Line, WebColour);
            till.MarkerStyle = MarkerStyle.Circle; till.MarkerSize = 6;
            web.MarkerStyle = MarkerStyle.Circle; web.MarkerSize = 6;

            bool any = false;
            foreach (DataRow r in t.Rows)
            {
                string p = (string)r["Period"];
                decimal a = (decimal)r[SalesAnalysisData.Till], b = (decimal)r[SalesAnalysisData.Website];
                till.Points.AddXY(p, a);
                till.Points[till.Points.Count - 1].ToolTip = p + "\nFarm till: " + Money(a);
                web.Points.AddXY(p, b);
                web.Points[web.Points.Count - 1].ToolTip = p + "\nWebsite: " + Money(b);
                any |= a > 0 || b > 0;
            }
            chartChannel.Series.Add(till);
            chartChannel.Series.Add(web);
            ChartArea area = chartChannel.ChartAreas[0];
            area.AxisY.LabelStyle.Format = "R #,##0";
            // Long ranges: label every few periods so the dates don't overlap.
            area.AxisX.Interval = Math.Max(1, t.Rows.Count / 14);
            area.AxisX.LabelStyle.Angle = t.Rows.Count > 14 ? -45 : 0;
            EmptyNote(chartChannel, !any);
        }

        // ---- 2. Revenue and profit per month ------------------------------
        private void DrawMonthly(DataTable t)
        {
            Reset(chartMonthly);
            Series rev = NewSeries("Revenue", SeriesChartType.Line, RevenueColour);
            Series pro = NewSeries("Profit", SeriesChartType.Line, ProfitColour);
            rev.MarkerStyle = MarkerStyle.Circle; rev.MarkerSize = 7;
            pro.MarkerStyle = MarkerStyle.Diamond; pro.MarkerSize = 7;

            bool any = false;
            foreach (DataRow r in t.Rows)
            {
                string m = (string)r["Month"];
                decimal a = (decimal)r["Revenue"], b = (decimal)r["Profit"];
                rev.Points.AddXY(m, a);
                rev.Points[rev.Points.Count - 1].ToolTip = m + "\nRevenue: " + Money(a);
                pro.Points.AddXY(m, b);
                pro.Points[pro.Points.Count - 1].ToolTip = m + "\nProfit: " + Money(b);
                any |= a != 0;
            }
            chartMonthly.Series.Add(rev);
            chartMonthly.Series.Add(pro);
            chartMonthly.ChartAreas[0].AxisY.LabelStyle.Format = "R #,##0";
            chartMonthly.ChartAreas[0].AxisX.LabelStyle.Angle = t.Rows.Count > 6 ? -45 : 0;
            EmptyNote(chartMonthly, !any);
        }

        // ---- 3. Payment methods (doughnut) --------------------------------
        private void DrawPayment(DataTable t)
        {
            Reset(chartPayment);
            Series s = new Series("Payment")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "Main",
                Legend = "Key",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                LabelForeColor = Color.White
            };
            s["DoughnutRadius"] = "55";
            s["PieLabelStyle"] = "Inside";

            decimal total = 0;
            foreach (DataRow r in t.Rows) total += (decimal)r["Revenue"];
            foreach (DataRow r in t.Rows)
            {
                string m = (string)r["Method"];
                decimal v = (decimal)r["Revenue"];
                int i = s.Points.AddY(v);
                DataPoint p = s.Points[i];
                p.LegendText = m;
                p.Label = total > 0 ? (v / total).ToString("P0", ReportChart.ZA) : "";
                p.ToolTip = m + "\n" + Money(v) + (total > 0 ? "  (" + (v / total).ToString("P0", ReportChart.ZA) + ")" : "");
                int colour = m == "Cash" ? 0 : m == "Card" ? 1 : m == "EFT" ? 2 : 3;
                p.Color = PieColours[colour];
                p.BorderColor = Color.White;
                p.BorderWidth = 2;
            }
            chartPayment.Series.Add(s);
            EmptyNote(chartPayment, total == 0);
        }

        // ---- 4. Top 5 customers -------------------------------------------
        private void DrawTopCustomers(DataTable t)
        {
            Reset(chartCustomers);
            Series s = NewSeries("Spent", SeriesChartType.Bar, TillColour);
            s.IsVisibleInLegend = false;
            s.IsValueShownAsLabel = true;
            s.LabelFormat = "R #,##0";
            s["PointWidth"] = "0.6";

            // A Bar chart draws the first point at the BOTTOM, so add the list in
            // reverse to put the biggest spender at the top.
            for (int i = t.Rows.Count - 1; i >= 0; i--)
            {
                string name = (string)t.Rows[i]["Customer"];
                decimal v = (decimal)t.Rows[i]["Spent"];
                s.Points.AddXY(name, v);
                s.Points[s.Points.Count - 1].ToolTip = name + "\nSpent: " + Money(v);
            }
            chartCustomers.Series.Add(s);
            chartCustomers.ChartAreas[0].AxisY.LabelStyle.Format = "R #,##0";
            EmptyNote(chartCustomers, t.Rows.Count == 0);
        }

        // ---- 5. Busiest days ----------------------------------------------
        private void DrawDays(DataTable t)
        {
            Reset(chartDays);
            Series s = NewSeries("Orders", SeriesChartType.Column, TillColour);
            s.IsVisibleInLegend = false;
            s.IsValueShownAsLabel = true;
            s["PointWidth"] = "0.65";

            int max = 0;
            foreach (DataRow r in t.Rows) max = Math.Max(max, (int)r["Orders"]);
            foreach (DataRow r in t.Rows)
            {
                string d = (string)r["Day"];
                int v = (int)r["Orders"];
                int i = s.Points.AddXY(d, v);
                s.Points[i].ToolTip = d + ": " + v + " order(s)";
                // Highlight the busiest day(s) so the answer jumps out.
                if (max > 0 && v == max) s.Points[i].Color = WebColour;
            }
            chartDays.Series.Add(s);
            chartDays.ChartAreas[0].AxisY.LabelStyle.Format = "0";
            EmptyNote(chartDays, max == 0);
        }
    }
}
