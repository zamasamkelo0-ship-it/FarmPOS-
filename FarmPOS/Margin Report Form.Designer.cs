namespace FarmPOS
{
    partial class Margin_Report_Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.btnThisYear = new System.Windows.Forms.Button();
            this.btnLast90 = new System.Windows.Forms.Button();
            this.btnLast30 = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabData = new System.Windows.Forms.TabPage();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.chartReport = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelChartBar = new System.Windows.Forms.Panel();
            this.btnSaveChart = new System.Windows.Forms.Button();
            this.lblChartHint = new System.Windows.Forms.Label();
            this.cboMetric = new System.Windows.Forms.ComboBox();
            this.lblMetric = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblAction = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.tabCrystal = new System.Windows.Forms.TabPage();
            this.crvReport = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.lblCrystalHint = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelHeader.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartReport)).BeginInit();
            this.panelChartBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.tabCrystal.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(74)))), ((int)(((byte)(28)))));
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 62);
            this.panelHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Profit by Product";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(199)))), ((int)(((byte)(106)))));
            this.lblSubtitle.Location = new System.Drawing.Point(19, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(420, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "What each product made the farm (till + website)  ·  Decision: which products to stock more of";
            //
            // panelFilter
            //
            this.panelFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(236)))), ((int)(((byte)(221)))));
            this.panelFilter.Controls.Add(this.btnThisYear);
            this.panelFilter.Controls.Add(this.btnLast90);
            this.panelFilter.Controls.Add(this.btnLast30);
            this.panelFilter.Controls.Add(this.btnBack);
            this.panelFilter.Controls.Add(this.btnExport);
            this.panelFilter.Controls.Add(this.btnRefresh);
            this.panelFilter.Controls.Add(this.dtpTo);
            this.panelFilter.Controls.Add(this.lblTo);
            this.panelFilter.Controls.Add(this.dtpFrom);
            this.panelFilter.Controls.Add(this.lblFrom);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 62);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1100, 52);
            this.panelFilter.TabIndex = 1;
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(16, 18);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(33, 13);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "From:";
            //
            // dtpFrom
            //
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(55, 14);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(110, 20);
            this.dtpFrom.TabIndex = 1;
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(178, 18);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(20, 13);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To:";
            //
            // dtpTo
            //
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(204, 14);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(110, 20);
            this.dtpTo.TabIndex = 3;
            //
            // btnLast30
            //
            this.btnLast30.Location = new System.Drawing.Point(326, 12);
            this.btnLast30.Name = "btnLast30";
            this.btnLast30.Size = new System.Drawing.Size(80, 25);
            this.btnLast30.TabIndex = 4;
            this.btnLast30.Text = "Last 30 days";
            this.btnLast30.UseVisualStyleBackColor = true;
            this.btnLast30.Click += new System.EventHandler(this.btnLast30_Click);
            //
            // btnLast90
            //
            this.btnLast90.Location = new System.Drawing.Point(410, 12);
            this.btnLast90.Name = "btnLast90";
            this.btnLast90.Size = new System.Drawing.Size(80, 25);
            this.btnLast90.TabIndex = 5;
            this.btnLast90.Text = "Last 90 days";
            this.btnLast90.UseVisualStyleBackColor = true;
            this.btnLast90.Click += new System.EventHandler(this.btnLast90_Click);
            //
            // btnThisYear
            //
            this.btnThisYear.Location = new System.Drawing.Point(494, 12);
            this.btnThisYear.Name = "btnThisYear";
            this.btnThisYear.Size = new System.Drawing.Size(80, 25);
            this.btnThisYear.TabIndex = 6;
            this.btnThisYear.Text = "This year";
            this.btnThisYear.UseVisualStyleBackColor = true;
            this.btnThisYear.Click += new System.EventHandler(this.btnThisYear_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(592, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 25);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Generate Report";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnExport
            //
            this.btnExport.Location = new System.Drawing.Point(710, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 25);
            this.btnExport.TabIndex = 8;
            this.btnExport.Text = "Export to CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // btnBack
            //
            this.btnBack.Location = new System.Drawing.Point(818, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 25);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back to Reports";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // tabControl1
            //
            this.tabControl1.Controls.Add(this.tabData);
            this.tabControl1.Controls.Add(this.tabCrystal);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 114);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1100, 564);
            this.tabControl1.TabIndex = 2;
            //
            // tabData
            //
            this.tabData.Controls.Add(this.splitMain);
            this.tabData.Location = new System.Drawing.Point(4, 22);
            this.tabData.Name = "tabData";
            this.tabData.Padding = new System.Windows.Forms.Padding(3);
            this.tabData.Size = new System.Drawing.Size(1092, 538);
            this.tabData.TabIndex = 0;
            this.tabData.Text = "Report Data && Chart";
            this.tabData.UseVisualStyleBackColor = true;
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(3, 3);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitMain.Panel1  (chart)
            //
            this.splitMain.Panel1.Controls.Add(this.chartReport);
            this.splitMain.Panel1.Controls.Add(this.panelChartBar);
            this.splitMain.Panel1MinSize = 160;
            //
            // splitMain.Panel2  (grid + summary)
            //
            this.splitMain.Panel2.Controls.Add(this.dgvReport);
            this.splitMain.Panel2.Controls.Add(this.panelSummary);
            this.splitMain.Panel2MinSize = 140;
            this.splitMain.Size = new System.Drawing.Size(1086, 532);
            this.splitMain.SplitterDistance = 270;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            //
            // chartReport
            //
            chartArea1.Name = "Main";
            this.chartReport.ChartAreas.Add(chartArea1);
            this.chartReport.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Status";
            this.chartReport.Legends.Add(legend1);
            this.chartReport.Location = new System.Drawing.Point(0, 36);
            this.chartReport.Name = "chartReport";
            series1.ChartArea = "Main";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Legend = "Status";
            series1.Name = "Values";
            this.chartReport.Series.Add(series1);
            this.chartReport.Size = new System.Drawing.Size(1086, 234);
            this.chartReport.TabIndex = 1;
            this.chartReport.Text = "Margin chart";
            this.chartReport.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chartReport_MouseClick);
            this.chartReport.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chartReport_MouseMove);
            //
            // panelChartBar
            //
            this.panelChartBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(239)))));
            this.panelChartBar.Controls.Add(this.btnSaveChart);
            this.panelChartBar.Controls.Add(this.lblChartHint);
            this.panelChartBar.Controls.Add(this.cboMetric);
            this.panelChartBar.Controls.Add(this.lblMetric);
            this.panelChartBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelChartBar.Location = new System.Drawing.Point(0, 0);
            this.panelChartBar.Name = "panelChartBar";
            this.panelChartBar.Size = new System.Drawing.Size(1086, 36);
            this.panelChartBar.TabIndex = 0;
            //
            // lblMetric
            //
            this.lblMetric.AutoSize = true;
            this.lblMetric.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMetric.Location = new System.Drawing.Point(10, 10);
            this.lblMetric.Name = "lblMetric";
            this.lblMetric.Size = new System.Drawing.Size(73, 15);
            this.lblMetric.TabIndex = 0;
            this.lblMetric.Text = "Chart shows:";
            //
            // cboMetric
            //
            this.cboMetric.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMetric.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboMetric.FormattingEnabled = true;
            this.cboMetric.Location = new System.Drawing.Point(92, 6);
            this.cboMetric.Name = "cboMetric";
            this.cboMetric.Size = new System.Drawing.Size(230, 23);
            this.cboMetric.TabIndex = 1;
            this.cboMetric.SelectedIndexChanged += new System.EventHandler(this.cboMetric_SelectedIndexChanged);
            //
            // lblChartHint
            //
            this.lblChartHint.AutoSize = true;
            this.lblChartHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblChartHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(117)))), ((int)(((byte)(102)))));
            this.lblChartHint.Location = new System.Drawing.Point(334, 11);
            this.lblChartHint.Name = "lblChartHint";
            this.lblChartHint.Size = new System.Drawing.Size(290, 15);
            this.lblChartHint.TabIndex = 2;
            this.lblChartHint.Text = "Hover a bar for its value  ·  click a bar to find it in the table";
            //
            // btnSaveChart
            //
            this.btnSaveChart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveChart.Location = new System.Drawing.Point(946, 5);
            this.btnSaveChart.Name = "btnSaveChart";
            this.btnSaveChart.Size = new System.Drawing.Size(130, 25);
            this.btnSaveChart.TabIndex = 3;
            this.btnSaveChart.Text = "Save Chart as PNG";
            this.btnSaveChart.UseVisualStyleBackColor = true;
            this.btnSaveChart.Click += new System.EventHandler(this.btnSaveChart_Click);
            //
            // dgvReport
            //
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(1086, 187);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.SelectionChanged += new System.EventHandler(this.dgvReport_SelectionChanged);
            //
            // panelSummary
            //
            this.panelSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(239)))));
            this.panelSummary.Controls.Add(this.lblAction);
            this.panelSummary.Controls.Add(this.lblSummary);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSummary.Location = new System.Drawing.Point(0, 187);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.panelSummary.Size = new System.Drawing.Size(1086, 69);
            this.panelSummary.TabIndex = 1;
            //
            // lblSummary
            //
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(10, 6);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(1066, 22);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "Summary";
            //
            // lblAction
            //
            this.lblAction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAction.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(117)))), ((int)(((byte)(102)))));
            this.lblAction.Location = new System.Drawing.Point(10, 28);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(1066, 35);
            this.lblAction.TabIndex = 1;
            this.lblAction.Text = "Action";
            //
            // tabCrystal
            //
            this.tabCrystal.Controls.Add(this.crvReport);
            this.tabCrystal.Controls.Add(this.lblCrystalHint);
            this.tabCrystal.Location = new System.Drawing.Point(4, 22);
            this.tabCrystal.Name = "tabCrystal";
            this.tabCrystal.Padding = new System.Windows.Forms.Padding(3);
            this.tabCrystal.Size = new System.Drawing.Size(1092, 538);
            this.tabCrystal.TabIndex = 1;
            this.tabCrystal.Text = "Crystal Report (printable)";
            this.tabCrystal.UseVisualStyleBackColor = true;
            //
            // crvReport
            //
            this.crvReport.ActiveViewIndex = -1;
            this.crvReport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvReport.Location = new System.Drawing.Point(3, 3);
            this.crvReport.Name = "crvReport";
            this.crvReport.Size = new System.Drawing.Size(1086, 532);
            this.crvReport.TabIndex = 0;
            this.crvReport.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            this.crvReport.Visible = false;
            //
            // lblCrystalHint
            //
            this.lblCrystalHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCrystalHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCrystalHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(117)))), ((int)(((byte)(102)))));
            this.lblCrystalHint.Location = new System.Drawing.Point(3, 3);
            this.lblCrystalHint.Name = "lblCrystalHint";
            this.lblCrystalHint.Padding = new System.Windows.Forms.Padding(40);
            this.lblCrystalHint.Size = new System.Drawing.Size(1086, 532);
            this.lblCrystalHint.TabIndex = 1;
            this.lblCrystalHint.Text = "Crystal layout not added yet.";
            this.lblCrystalHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 678);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip1.TabIndex = 3;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 17);
            this.lblStatus.Text = "Ready";
            //
            // Margin_Report_Form
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Margin_Report_Form";
            this.Text = "Profit by Product Report";
            this.Load += new System.EventHandler(this.Margin_Report_Form_Load);
            this.Shown += new System.EventHandler(this.Margin_Report_Form_Shown);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabData.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartReport)).EndInit();
            this.panelChartBar.ResumeLayout(false);
            this.panelChartBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.tabCrystal.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Button btnThisYear;
        private System.Windows.Forms.Button btnLast90;
        private System.Windows.Forms.Button btnLast30;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabData;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartReport;
        private System.Windows.Forms.Panel panelChartBar;
        private System.Windows.Forms.Button btnSaveChart;
        private System.Windows.Forms.Label lblChartHint;
        private System.Windows.Forms.ComboBox cboMetric;
        private System.Windows.Forms.Label lblMetric;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblAction;
        private System.Windows.Forms.TabPage tabCrystal;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvReport;
        private System.Windows.Forms.Label lblCrystalHint;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
