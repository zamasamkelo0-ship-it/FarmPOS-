using System;
using System.Drawing;
using System.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// M4 (lecturer feedback): "Reports should have their own section, not all
    /// bundled in the menu bar."
    ///
    /// The main menu now has ONE "Reports" item (Manager only) that opens this
    /// screen. Each tile opens a report; closing the report comes back here, and
    /// "Back to Main Menu" returns to the menu (see Navigator.cs).
    /// </summary>
    public class ReportsCentreForm : BaseForm
    {
        private static readonly Color HeaderGreen = Color.FromArgb(43, 74, 28);
        private static readonly Color Gold = Color.FromArgb(227, 199, 106);
        private static readonly Color Cream = Color.FromArgb(242, 236, 221);
        private static readonly Color Ink = Color.FromArgb(34, 48, 26);
        private static readonly Color Muted = Color.FromArgb(107, 117, 102);
        private static readonly Color Brand = Color.FromArgb(63, 107, 41);

        public ReportsCentreForm()
        {
            Text = "Robyn Sunrise - Reports";
            BackColor = Cream;
            Font = new Font("Segoe UI", 9F);

            Panel header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = HeaderGreen };
            header.Controls.Add(new Label
            {
                Text = "Reports",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(18, 6)
            });
            header.Controls.Add(new Label
            {
                Text = "Every report reads the live database, so sales from the farm till AND the website are included.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(20, 42)
            });

            FlowLayoutPanel tiles = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 20),
                AutoScroll = true,
                BackColor = Cream
            };

            tiles.Controls.Add(Tile("Sales Analysis", "NEW",
                "Five graphs: website vs till sales, revenue and profit per month, payment methods, top 5 customers and the busiest days.",
                () => new SalesAnalysisForm(), true));
            tiles.Controls.Add(Tile("Stock & Reorder Report", null,
                "Which products are out of stock or running low compared with what has been selling.",
                () => new Stock_Report_Form(), false));
            tiles.Controls.Add(Tile("Profit Report", null,
                "Revenue, cost and profit for every product (paid sales only).",
                () => new Margin_Report_Form(), false));
            tiles.Controls.Add(Tile("Product Sales Report", null,
                "Printable Crystal report of sales per product.",
                () => new Form_Report(), false));
            tiles.Controls.Add(Tile("Customer Sales Report", null,
                "Printable Crystal report of what each customer bought.",
                () => new Customer_Report_Form(), false));

            FlowLayoutPanel footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                Padding = new Padding(24, 10, 24, 10),
                BackColor = Cream
            };
            Button back = new Button { Text = "Back to Main Menu", Width = 160, Height = 34 };
            back.Click += (s, e) => Close();
            footer.Controls.Add(back);

            Controls.Add(tiles);
            Controls.Add(footer);
            Controls.Add(header);
        }

        /// <summary>One big clickable tile: title, optional badge, one-line description.</summary>
        private Control Tile(string title, string badge, string description, Func<Form> open, bool highlight)
        {
            Panel tile = new Panel
            {
                Width = 330,
                Height = 150,
                Margin = new Padding(10),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            Panel stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = highlight ? Color.FromArgb(196, 120, 22) : Brand };
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Ink,
                AutoSize = true,
                Location = new Point(20, 14)
            };
            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                Location = new Point(20, 46),
                Size = new Size(295, 56)
            };
            Button btn = new Button
            {
                Text = "Open",
                Location = new Point(20, 106),
                Size = new Size(90, 30),
                BackColor = Brand,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;

            tile.Controls.Add(btn);
            tile.Controls.Add(lblDesc);
            tile.Controls.Add(lblTitle);
            tile.Controls.Add(stripe);

            if (badge != null)
            {
                Label lblBadge = new Label
                {
                    Text = badge,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(196, 120, 22),
                    AutoSize = true,
                    Padding = new Padding(4, 1, 4, 1),
                    Location = new Point(270, 18)
                };
                tile.Controls.Add(lblBadge);
                lblBadge.BringToFront();
            }

            // The whole tile is clickable, not just the button.
            EventHandler go = (s, e) => Navigator.Open(this, open());
            btn.Click += go;
            tile.Click += go;
            lblTitle.Click += go;
            lblDesc.Click += go;
            return tile;
        }
    }
}
