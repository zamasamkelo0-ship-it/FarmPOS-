namespace FarmPOS
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.loginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.placeOrderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.onlineOrdersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageInventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsCentreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customerSalesReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stockReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.marginReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loginToolStripMenuItem,
            this.registerToolStripMenuItem,
            this.placeOrderToolStripMenuItem,
            this.onlineOrdersToolStripMenuItem,
            this.manageInventoryToolStripMenuItem,
            this.reportsCentreToolStripMenuItem,
            this.reportToolStripMenuItem,
            this.customerSalesReportToolStripMenuItem,
            this.stockReportToolStripMenuItem,
            this.marginReportToolStripMenuItem,
            this.helpPageToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // loginToolStripMenuItem
            // 
            this.loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            this.loginToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
            this.loginToolStripMenuItem.Text = "Login";
            this.loginToolStripMenuItem.Click += new System.EventHandler(this.loginToolStripMenuItem_Click);
            // 
            // registerToolStripMenuItem
            // 
            this.registerToolStripMenuItem.Name = "registerToolStripMenuItem";
            this.registerToolStripMenuItem.Size = new System.Drawing.Size(137, 20);
            this.registerToolStripMenuItem.Text = "Customer Information";
            this.registerToolStripMenuItem.Click += new System.EventHandler(this.registerToolStripMenuItem_Click);
            // 
            // placeOrderToolStripMenuItem
            // 
            this.placeOrderToolStripMenuItem.Name = "placeOrderToolStripMenuItem";
            this.placeOrderToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.placeOrderToolStripMenuItem.Text = "Place Order";
            this.placeOrderToolStripMenuItem.Click += new System.EventHandler(this.placeOrderToolStripMenuItem_Click);
            // 
            // onlineOrdersToolStripMenuItem
            // 
            this.onlineOrdersToolStripMenuItem.Name = "onlineOrdersToolStripMenuItem";
            this.onlineOrdersToolStripMenuItem.Size = new System.Drawing.Size(92, 20);
            this.onlineOrdersToolStripMenuItem.Text = "Online Orders";
            this.onlineOrdersToolStripMenuItem.ToolTipText = "Website orders waiting for the customer to pay on collection";
            this.onlineOrdersToolStripMenuItem.Click += new System.EventHandler(this.onlineOrdersToolStripMenuItem_Click);
            // 
            // manageInventoryToolStripMenuItem
            // 
            this.manageInventoryToolStripMenuItem.Name = "manageInventoryToolStripMenuItem";
            this.manageInventoryToolStripMenuItem.Size = new System.Drawing.Size(115, 20);
            this.manageInventoryToolStripMenuItem.Text = "Manage Inventory";
            this.manageInventoryToolStripMenuItem.Click += new System.EventHandler(this.manageInventoryToolStripMenuItem_Click);
            // 
            // reportsCentreToolStripMenuItem
            // 
            this.reportsCentreToolStripMenuItem.Name = "reportsCentreToolStripMenuItem";
            this.reportsCentreToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsCentreToolStripMenuItem.Text = "Reports";
            this.reportsCentreToolStripMenuItem.ToolTipText = "All reports and the Sales Analysis graphs in one place";
            this.reportsCentreToolStripMenuItem.Click += new System.EventHandler(this.reportsCentreToolStripMenuItem_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(99, 20);
            this.reportToolStripMenuItem.Text = "Product Report";
            this.reportToolStripMenuItem.Visible = false;
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // customerSalesReportToolStripMenuItem
            // 
            this.customerSalesReportToolStripMenuItem.Name = "customerSalesReportToolStripMenuItem";
            this.customerSalesReportToolStripMenuItem.Size = new System.Drawing.Size(138, 20);
            this.customerSalesReportToolStripMenuItem.Text = "Customer Sales Report";
            this.customerSalesReportToolStripMenuItem.Visible = false;
            this.customerSalesReportToolStripMenuItem.Click += new System.EventHandler(this.customerSalesReportToolStripMenuItem_Click);
            // 
            // stockReportToolStripMenuItem
            // 
            this.stockReportToolStripMenuItem.Name = "stockReportToolStripMenuItem";
            this.stockReportToolStripMenuItem.Size = new System.Drawing.Size(143, 20);
            this.stockReportToolStripMenuItem.Text = "Stock && Reorder Report";
            this.stockReportToolStripMenuItem.Visible = false;
            this.stockReportToolStripMenuItem.Click += new System.EventHandler(this.stockReportToolStripMenuItem_Click);
            // 
            // marginReportToolStripMenuItem
            // 
            this.marginReportToolStripMenuItem.Name = "marginReportToolStripMenuItem";
            this.marginReportToolStripMenuItem.Size = new System.Drawing.Size(86, 20);
            this.marginReportToolStripMenuItem.Text = "Profit Report";
            this.marginReportToolStripMenuItem.Visible = false;
            this.marginReportToolStripMenuItem.Click += new System.EventHandler(this.marginReportToolStripMenuItem_Click);
            // 
            // helpPageToolStripMenuItem
            // 
            this.helpPageToolStripMenuItem.Name = "helpPageToolStripMenuItem";
            this.helpPageToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.helpPageToolStripMenuItem.Text = "Help page";
            this.helpPageToolStripMenuItem.Click += new System.EventHandler(this.helpPageToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.logoutToolStripMenuItem.Text = "Log out";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem loginToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem placeOrderToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem onlineOrdersToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem manageInventoryToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem reportsCentreToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem registerToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customerSalesReportToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem stockReportToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem marginReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpPageToolStripMenuItem;
    }
}

