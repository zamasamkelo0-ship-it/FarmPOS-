using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FarmPOS
{
    /// <summary>One thing the chart can plot, e.g. "Profit". The "Chart shows" drop-down lists these.</summary>
    public class ChartMetric
    {
        public string Caption { get; set; }       // shown in the drop-down
        public string Column { get; set; }        // DataTable column to plot
        public bool IsMoney { get; set; }         // show as Rand
        public string Unit { get; set; }          // e.g. "units"
        public bool LowestFirst { get; set; }     // smallest bar at the top (most urgent first)
        public string ReadingHint { get; set; }   // one sentence under the title

        public override string ToString() { return Caption; }
    }

    /// <summary>What each bar remembers about itself (kept in DataPoint.Tag).</summary>
    public class PointInfo
    {
        public int ProductId { get; set; }
        public decimal Value { get; set; }
        public string PermanentLabel { get; set; }   // stays visible, e.g. "OUT OF STOCK"
    }

    /// <summary>
    /// The bar chart shared by the Stock and Profit reports.
    ///
    ///   - One bar per product, ranked, so the answer is at the top.
    ///   - One measure at a time (the drop-down switches it) on one axis.
    ///   - Colour only where it means something: on the Stock report, bars are
    ///     green (OK), amber (LOW) or red (OUT OF STOCK). The legend, the tooltip
    ///     and the table say the same thing in words, so colour is never the only
    ///     signal. The Profit report has no status, so its bars are one colour.
    ///   - Click a bar to outline it, show its value, and find its row in the table.
    /// </summary>
    public static class ReportChart
    {
        /// <summary>South African formatting: R 1 234,56.</summary>
        public static readonly CultureInfo ZA = CultureInfo.GetCultureInfo("en-ZA");

        public const string AreaName = "Main";
        public const string SeriesName = "Values";
        public const string LegendName = "Status";

        private static readonly Color Ink = Color.FromArgb(34, 48, 26);
        private static readonly Color InkMuted = Color.FromArgb(107, 117, 102);
        private static readonly Color GridLine = Color.FromArgb(232, 228, 216);
        private static readonly Color SelectedOutline = Color.FromArgb(20, 28, 14);

        /// <summary>Single-colour bars (Robyn Sunrise field green).</summary>
        public static readonly Color Brand = Color.FromArgb(63, 107, 41);

        // Status colours, checked for colour-blind separation.
        public static readonly Color StatusOk = ColorTranslator.FromHtml("#0ca30c");
        public static readonly Color StatusLow = ColorTranslator.FromHtml("#fab219");
        public static readonly Color StatusOut = ColorTranslator.FromHtml("#d03b3b");

        /// <summary>Sets up the chart's look once. Call after InitializeComponent().</summary>
        public static void Configure(Chart chart)
        {
            chart.BackColor = Color.White;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea area = chart.ChartAreas[AreaName];
            area.BackColor = Color.White;

            // Product names axis. Bar charts draw the first bar at the bottom;
            // reversing it puts the top-ranked product at the top.
            area.AxisX.IsReversed = true;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = GridLine;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            area.AxisX.LabelStyle.ForeColor = Ink;

            // Value axis, with faint grid lines.
            area.AxisY.IsStartedFromZero = true;
            area.AxisY.MajorGrid.LineColor = GridLine;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LineColor = GridLine;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.LabelStyle.ForeColor = InkMuted;
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F);
            area.AxisY.TitleForeColor = InkMuted;

            Series s = chart.Series[SeriesName];
            s.ChartType = SeriesChartType.Bar;
            s.ChartArea = AreaName;
            s.Color = Brand;
            s["PointWidth"] = "0.62";
            s.IsVisibleInLegend = false;
            s.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            s.LabelForeColor = Ink;

            if (chart.Titles.Count == 0) chart.Titles.Add(new Title());
            chart.Titles[0].Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            chart.Titles[0].ForeColor = Ink;
            chart.Titles[0].Alignment = ContentAlignment.TopLeft;

            if (chart.Titles.Count == 1) chart.Titles.Add(new Title());
            chart.Titles[1].Font = new Font("Segoe UI", 8.5F);
            chart.Titles[1].ForeColor = InkMuted;
            chart.Titles[1].Alignment = ContentAlignment.TopLeft;

            Legend legend = chart.Legends[LegendName];
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Far;
            legend.Font = new Font("Segoe UI", 8.5F);
            legend.ForeColor = Ink;
            legend.Enabled = false;
        }

        /// <summary>Draws one measure as ranked bars.</summary>
        /// <param name="colourFor">Bar colour per row, or null for the single brand colour.</param>
        /// <param name="extraTooltip">Extra tooltip line per row, or null.</param>
        /// <param name="noteFor">Permanent label per row (e.g. "LOW"), or null. Keep it to the rows that matter.</param>
        public static void Plot(Chart chart, DataTable table, ChartMetric metric, string title,
                                Func<DataRow, Color> colourFor,
                                Func<DataRow, string> extraTooltip,
                                Func<DataRow, string> noteFor)
        {
            Series s = chart.Series[SeriesName];
            s.Points.Clear();

            chart.Titles[0].Text = title;
            chart.Titles[1].Text = metric.ReadingHint ?? string.Empty;

            if (table == null || table.Rows.Count == 0)
            {
                chart.Titles[1].Text = "No data for this period. Try a wider date range.";
                return;
            }

            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow r in table.Rows) rows.Add(r);

            rows.Sort(delegate (DataRow a, DataRow b)
            {
                int cmp = Convert.ToDecimal(a[metric.Column]).CompareTo(Convert.ToDecimal(b[metric.Column]));
                return metric.LowestFirst ? cmp : -cmp;
            });

            foreach (DataRow r in rows)
            {
                decimal value = Convert.ToDecimal(r[metric.Column]);
                string name = Convert.ToString(r["ProductName"]);

                DataPoint p = s.Points[s.Points.AddXY(name, (double)value)];

                // A short permanent label for the rows that must not be missed.
                // A zero has no visible bar, so the label is the only thing showing.
                string note = noteFor != null ? noteFor(r) : null;
                string permanent = null;
                if (!string.IsNullOrEmpty(note))
                    permanent = value == 0 ? note : FormatValue(metric, value) + "  " + note;

                p.Tag = new PointInfo { ProductId = Convert.ToInt32(r["ProductID"]), Value = value, PermanentLabel = permanent };
                p.Label = permanent ?? string.Empty;

                Color fill = colourFor != null ? colourFor(r) : Brand;
                p.Color = fill;
                p.BorderColor = Darker(fill);
                p.BorderWidth = 1;

                string tip = name + "\n" + metric.Caption + ": " + FormatValue(metric, value);
                if (extraTooltip != null)
                {
                    string extra = extraTooltip(r);
                    if (!string.IsNullOrEmpty(extra)) tip += "\n" + extra;
                }
                p.ToolTip = tip + "\n(click to find it in the table)";
            }

            ChartArea area = chart.ChartAreas[AreaName];
            area.AxisY.LabelStyle.Format = metric.IsMoney ? "R #,##0" : "#,##0";
            area.AxisY.Title = metric.IsMoney || string.IsNullOrEmpty(metric.Unit)
                ? metric.Caption
                : metric.Caption + " (" + metric.Unit + ")";
            area.RecalculateAxesScale();
        }

        /// <summary>Outlines and labels the chosen product's bar; clears the rest. Null clears all.</summary>
        public static void Highlight(Chart chart, ChartMetric metric, int? productId)
        {
            foreach (DataPoint p in chart.Series[SeriesName].Points)
            {
                PointInfo info = p.Tag as PointInfo;
                if (info == null) continue;

                bool selected = productId.HasValue && info.ProductId == productId.Value;
                p.BorderColor = selected ? SelectedOutline : Darker(p.Color);
                p.BorderWidth = selected ? 3 : 1;
                p.Label = info.PermanentLabel ?? (selected && metric != null ? FormatValue(metric, info.Value) : string.Empty);
            }
        }

        /// <summary>
        /// The product under the mouse, or null. The whole row the bar sits in counts,
        /// so a short bar is as easy to click as a long one.
        /// </summary>
        public static int? ProductIdAt(Chart chart, int x, int y)
        {
            Series s = chart.Series[SeriesName];
            if (s.Points.Count == 0) return null;

            try
            {
                HitTestResult hit = chart.HitTest(x, y);

                if (hit.ChartElementType == ChartElementType.DataPoint && hit.PointIndex >= 0)
                {
                    PointInfo info = hit.Series.Points[hit.PointIndex].Tag as PointInfo;
                    return info != null ? (int?)info.ProductId : null;
                }

                if (hit.ChartElementType == ChartElementType.PlottingArea ||
                    hit.ChartElementType == ChartElementType.Gridlines ||
                    hit.ChartElementType == ChartElementType.AxisLabels ||
                    hit.ChartElementType == ChartElementType.DataPointLabel)
                {
                    // Bars sit at positions 1..n on the product axis.
                    int index = (int)Math.Round(chart.ChartAreas[AreaName].AxisX.PixelPositionToValue(y)) - 1;
                    if (index >= 0 && index < s.Points.Count)
                    {
                        PointInfo info = s.Points[index].Tag as PointInfo;
                        return info != null ? (int?)info.ProductId : null;
                    }
                }
            }
            catch (Exception)
            {
                // Can throw before the chart has painted once - the click just does nothing.
            }

            return null;
        }

        /// <summary>Stock legend, listing only the statuses actually on screen.</summary>
        public static void ShowStatusLegend(Chart chart, IEnumerable<string> statusesPresent)
        {
            Legend legend = chart.Legends[LegendName];
            legend.CustomItems.Clear();

            HashSet<string> present = new HashSet<string>(statusesPresent);
            foreach (string status in new[] { "OUT OF STOCK", "LOW", "OK" })
            {
                if (!present.Contains(status)) continue;

                LegendItem item = new LegendItem();
                item.Name = status;
                item.Color = StatusColour(status);
                item.BorderColor = Darker(item.Color);
                item.ImageStyle = LegendImageStyle.Rectangle;
                legend.CustomItems.Add(item);
            }

            legend.Enabled = legend.CustomItems.Count > 0;
        }

        public static void HideLegend(Chart chart)
        {
            chart.Legends[LegendName].CustomItems.Clear();
            chart.Legends[LegendName].Enabled = false;
        }

        public static Color StatusColour(string status)
        {
            if (status == "OUT OF STOCK") return StatusOut;
            if (status == "LOW") return StatusLow;
            return StatusOk;
        }

        /// <summary>Saves the chart exactly as shown, as a PNG.</summary>
        public static void SaveAsPng(Chart chart, string suggestedName, IWin32Window owner)
        {
            if (chart.Series[SeriesName].Points.Count == 0)
            {
                MessageBox.Show(owner, "There is no chart to save yet. Generate the report first.",
                                "Nothing to save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG image (*.png)|*.png";
                dlg.FileName = suggestedName + " " + DateTime.Now.ToString("yyyy-MM-dd") + ".png";
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;

                try
                {
                    chart.SaveImage(dlg.FileName, ChartImageFormat.Png);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "The chart could not be saved.\r\n\r\n" + ex.Message,
                                    "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        public static string FormatValue(ChartMetric metric, decimal value)
        {
            if (metric.IsMoney) return value.ToString("C2", ZA);
            string text = value.ToString("#,##0", ZA);
            return string.IsNullOrEmpty(metric.Unit) ? text : text + " " + metric.Unit;
        }

        private static Color Darker(Color c)
        {
            return Color.FromArgb(c.A, (int)(c.R * 0.8), (int)(c.G * 0.8), (int)(c.B * 0.8));
        }
    }
}
