namespace FarmPOS
{
    partial class Form_Report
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
            this.components = new System.ComponentModel.Container();
            this.saleTableAdapter1 = new FarmPOS.ist3bzDataSetTableAdapters.SaleTableAdapter();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.sales_Report1 = new FarmPOS.Sales_Report();
            this.ist3bzDataSet11 = new FarmPOS.ist3bzDataSet1();
            this.saleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.saleTableAdapter = new FarmPOS.ist3bzDataSet1TableAdapters.SaleTableAdapter();
            this.tableAdapterManager = new FarmPOS.ist3bzDataSet1TableAdapters.TableAdapterManager();
            this.productTableAdapter1 = new FarmPOS.ist3bzDataSetTableAdapters.ProductTableAdapter();
            this.productBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productTableAdapter = new FarmPOS.ist3bzDataSet1TableAdapters.ProductTableAdapter();
            this.saleItemTableAdapter1 = new FarmPOS.ist3bzDataSetTableAdapters.SaleItemTableAdapter();
            this.saleItemBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.saleItemTableAdapter = new FarmPOS.ist3bzDataSet1TableAdapters.SaleItemTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ist3bzDataSet11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleItemBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // saleTableAdapter1
            // 
            this.saleTableAdapter1.ClearBeforeFill = true;
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.ReportSource = this.sales_Report1;
            this.crystalReportViewer1.Size = new System.Drawing.Size(960, 643);
            this.crystalReportViewer1.TabIndex = 0;
            this.crystalReportViewer1.Load += new System.EventHandler(this.crystalReportViewer1_Load);
            // 
            // ist3bzDataSet11
            // 
            this.ist3bzDataSet11.DataSetName = "ist3bzDataSet1";
            this.ist3bzDataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // saleBindingSource
            // 
            this.saleBindingSource.DataMember = "Sale";
            this.saleBindingSource.DataSource = this.ist3bzDataSet11;
            // 
            // saleTableAdapter
            // 
            this.saleTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CustomerTableAdapter = null;
            this.tableAdapterManager.OrderItemTableAdapter = null;
            this.tableAdapterManager.OrderTableAdapter = null;
            this.tableAdapterManager.ProductTableAdapter = null;
            this.tableAdapterManager.SaleItem1TableAdapter = null;
            this.tableAdapterManager.SaleItemTableAdapter = null;
            this.tableAdapterManager.SaleTableAdapter = this.saleTableAdapter;
            this.tableAdapterManager.StaffTableAdapter = null;
            this.tableAdapterManager.SupplierTableAdapter = null;
            this.tableAdapterManager.TypeTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = FarmPOS.ist3bzDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productTableAdapter1
            // 
            this.productTableAdapter1.ClearBeforeFill = true;
            // 
            // productBindingSource
            // 
            this.productBindingSource.DataMember = "Product";
            this.productBindingSource.DataSource = this.ist3bzDataSet11;
            // 
            // productTableAdapter
            // 
            this.productTableAdapter.ClearBeforeFill = true;
            // 
            // saleItemTableAdapter1
            // 
            this.saleItemTableAdapter1.ClearBeforeFill = true;
            // 
            // saleItemBindingSource
            // 
            this.saleItemBindingSource.DataMember = "SaleItem";
            this.saleItemBindingSource.DataSource = this.ist3bzDataSet11;
            // 
            // saleItemTableAdapter
            // 
            this.saleItemTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(101, 591);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 643);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.crystalReportViewer1);
            this.Name = "Form_Report";
            this.Text = "Form_Report";
            this.Load += new System.EventHandler(this.Form_Report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ist3bzDataSet11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleItemBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ist3bzDataSetTableAdapters.SaleTableAdapter saleTableAdapter1;
        private ist3bzDataSet1 ist3bzDataSet11;
        private System.Windows.Forms.BindingSource saleBindingSource;
        private ist3bzDataSet1TableAdapters.SaleTableAdapter saleTableAdapter;
        private ist3bzDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private Sales_Report sales_Report1;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private ist3bzDataSetTableAdapters.ProductTableAdapter productTableAdapter1;
        private System.Windows.Forms.BindingSource productBindingSource;
        private ist3bzDataSet1TableAdapters.ProductTableAdapter productTableAdapter;
        private ist3bzDataSetTableAdapters.SaleItemTableAdapter saleItemTableAdapter1;
        private System.Windows.Forms.BindingSource saleItemBindingSource;
        private ist3bzDataSet1TableAdapters.SaleItemTableAdapter saleItemTableAdapter;
        private System.Windows.Forms.Button button1;
    }
}