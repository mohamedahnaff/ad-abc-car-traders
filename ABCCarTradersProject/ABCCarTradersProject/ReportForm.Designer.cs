namespace ABCCarTradersProject
{
    partial class ReportForm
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
            this.reportTableDgv = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.fromDatePicker = new System.Windows.Forms.DateTimePicker();
            this.toDatePicker = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.reportTopPanel = new System.Windows.Forms.Panel();
            this.sparePartsSalesCompoBtn = new System.Windows.Forms.Button();
            this.carSalesCompoBtn = new System.Windows.Forms.Button();
            this.reportItemLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.reportTableDgv)).BeginInit();
            this.reportTopPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // reportTableDgv
            // 
            this.reportTableDgv.AllowUserToAddRows = false;
            this.reportTableDgv.AllowUserToDeleteRows = false;
            this.reportTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.reportTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.reportTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.reportTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reportTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reportTableDgv.Location = new System.Drawing.Point(12, 220);
            this.reportTableDgv.Name = "reportTableDgv";
            this.reportTableDgv.ReadOnly = true;
            this.reportTableDgv.RowHeadersWidth = 62;
            this.reportTableDgv.RowTemplate.Height = 28;
            this.reportTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.reportTableDgv.Size = new System.Drawing.Size(876, 525);
            this.reportTableDgv.TabIndex = 103;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label6.Location = new System.Drawing.Point(15, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 23);
            this.label6.TabIndex = 106;
            this.label6.Text = "From: ";
            // 
            // fromDatePicker
            // 
            this.fromDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromDatePicker.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.fromDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fromDatePicker.Location = new System.Drawing.Point(116, 157);
            this.fromDatePicker.Name = "fromDatePicker";
            this.fromDatePicker.Size = new System.Drawing.Size(200, 32);
            this.fromDatePicker.TabIndex = 107;
            // 
            // toDatePicker
            // 
            this.toDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toDatePicker.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.toDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.toDatePicker.Location = new System.Drawing.Point(688, 157);
            this.toDatePicker.Name = "toDatePicker";
            this.toDatePicker.Size = new System.Drawing.Size(200, 32);
            this.toDatePicker.TabIndex = 109;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label1.Location = new System.Drawing.Point(614, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 23);
            this.label1.TabIndex = 108;
            this.label1.Text = "To: ";
            // 
            // reportTopPanel
            // 
            this.reportTopPanel.Controls.Add(this.sparePartsSalesCompoBtn);
            this.reportTopPanel.Controls.Add(this.carSalesCompoBtn);
            this.reportTopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.reportTopPanel.Location = new System.Drawing.Point(0, 0);
            this.reportTopPanel.Name = "reportTopPanel";
            this.reportTopPanel.Size = new System.Drawing.Size(900, 45);
            this.reportTopPanel.TabIndex = 110;
            // 
            // sparePartsSalesCompoBtn
            // 
            this.sparePartsSalesCompoBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.sparePartsSalesCompoBtn.Dock = System.Windows.Forms.DockStyle.Left;
            this.sparePartsSalesCompoBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sparePartsSalesCompoBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.sparePartsSalesCompoBtn.ForeColor = System.Drawing.Color.Maroon;
            this.sparePartsSalesCompoBtn.Location = new System.Drawing.Point(450, 0);
            this.sparePartsSalesCompoBtn.Name = "sparePartsSalesCompoBtn";
            this.sparePartsSalesCompoBtn.Size = new System.Drawing.Size(450, 45);
            this.sparePartsSalesCompoBtn.TabIndex = 4;
            this.sparePartsSalesCompoBtn.Text = "Spare Parts Sales";
            this.sparePartsSalesCompoBtn.UseVisualStyleBackColor = false;
            // 
            // carSalesCompoBtn
            // 
            this.carSalesCompoBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.carSalesCompoBtn.Dock = System.Windows.Forms.DockStyle.Left;
            this.carSalesCompoBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.carSalesCompoBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.carSalesCompoBtn.ForeColor = System.Drawing.Color.Maroon;
            this.carSalesCompoBtn.Location = new System.Drawing.Point(0, 0);
            this.carSalesCompoBtn.Name = "carSalesCompoBtn";
            this.carSalesCompoBtn.Size = new System.Drawing.Size(450, 45);
            this.carSalesCompoBtn.TabIndex = 3;
            this.carSalesCompoBtn.Text = "Car Sales";
            this.carSalesCompoBtn.UseVisualStyleBackColor = false;
            // 
            // reportItemLbl
            // 
            this.reportItemLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.reportItemLbl.AutoSize = true;
            this.reportItemLbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportItemLbl.Location = new System.Drawing.Point(336, 83);
            this.reportItemLbl.Name = "reportItemLbl";
            this.reportItemLbl.Size = new System.Drawing.Size(207, 28);
            this.reportItemLbl.TabIndex = 111;
            this.reportItemLbl.Text = "Car Sales Details";
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.reportItemLbl);
            this.Controls.Add(this.reportTopPanel);
            this.Controls.Add(this.toDatePicker);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fromDatePicker);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.reportTableDgv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReportForm";
            this.Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)(this.reportTableDgv)).EndInit();
            this.reportTopPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.DataGridView reportTableDgv;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.DateTimePicker fromDatePicker;
        internal System.Windows.Forms.DateTimePicker toDatePicker;
        internal System.Windows.Forms.Panel reportTopPanel;
        internal System.Windows.Forms.Button carSalesCompoBtn;
        internal System.Windows.Forms.Button sparePartsSalesCompoBtn;
        internal System.Windows.Forms.Label reportItemLbl;
    }
}