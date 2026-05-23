namespace DbMid.Reports
{
    partial class Form3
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.incomeReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.expenseReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.profitLossReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.incomeReportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.expenseReportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.profitLossReportBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.incomeReportBindingSource;
            reportDataSource2.Name = "DataSet2";
            reportDataSource2.Value = this.expenseReportBindingSource;
            reportDataSource3.Name = "DataSet3";
            reportDataSource3.Value = this.profitLossReportBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "DbMid.Reports.Report3.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(800, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // incomeReportBindingSource
            // 
            this.incomeReportBindingSource.DataSource = typeof(DbMid.BL.IncomeReport);
            // 
            // expenseReportBindingSource
            // 
            this.expenseReportBindingSource.DataSource = typeof(DbMid.BL.ExpenseReport);
            // 
            // profitLossReportBindingSource
            // 
            this.profitLossReportBindingSource.DataSource = typeof(DbMid.BL.ProfitLossReport);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.incomeReportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.expenseReportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.profitLossReportBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource incomeReportBindingSource;
        private System.Windows.Forms.BindingSource expenseReportBindingSource;
        private System.Windows.Forms.BindingSource profitLossReportBindingSource;
    }
}