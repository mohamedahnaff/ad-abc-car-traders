namespace ABCCarTradersProject
{
    partial class CarBillPaymentForm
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
            this.paymentTypeIdCmb = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.amountTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.carBillPaymentTableDgv = new System.Windows.Forms.DataGridView();
            this.payBtn = new System.Windows.Forms.Button();
            this.backBtn = new System.Windows.Forms.Button();
            this.carOrderIdTxt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.carBillPaymentTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // paymentTypeIdCmb
            // 
            this.paymentTypeIdCmb.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.paymentTypeIdCmb.FormattingEnabled = true;
            this.paymentTypeIdCmb.ImeMode = System.Windows.Forms.ImeMode.AlphaFull;
            this.paymentTypeIdCmb.Location = new System.Drawing.Point(377, 238);
            this.paymentTypeIdCmb.Name = "paymentTypeIdCmb";
            this.paymentTypeIdCmb.Size = new System.Drawing.Size(324, 38);
            this.paymentTypeIdCmb.TabIndex = 108;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.label10.Location = new System.Drawing.Point(120, 241);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(227, 30);
            this.label10.TabIndex = 107;
            this.label10.Text = "Payment Type ID: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.label3.Location = new System.Drawing.Point(172, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 30);
            this.label3.TabIndex = 105;
            this.label3.Text = "Car Order ID: ";
            // 
            // amountTxt
            // 
            this.amountTxt.Enabled = false;
            this.amountTxt.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.amountTxt.Location = new System.Drawing.Point(377, 129);
            this.amountTxt.Name = "amountTxt";
            this.amountTxt.Size = new System.Drawing.Size(324, 37);
            this.amountTxt.TabIndex = 96;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.label6.Location = new System.Drawing.Point(225, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 30);
            this.label6.TabIndex = 95;
            this.label6.Text = "Amount: ";
            // 
            // carBillPaymentTableDgv
            // 
            this.carBillPaymentTableDgv.AllowUserToAddRows = false;
            this.carBillPaymentTableDgv.AllowUserToDeleteRows = false;
            this.carBillPaymentTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.carBillPaymentTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.carBillPaymentTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.carBillPaymentTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.carBillPaymentTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.carBillPaymentTableDgv.Location = new System.Drawing.Point(26, 481);
            this.carBillPaymentTableDgv.Name = "carBillPaymentTableDgv";
            this.carBillPaymentTableDgv.ReadOnly = true;
            this.carBillPaymentTableDgv.RowHeadersWidth = 62;
            this.carBillPaymentTableDgv.RowTemplate.Height = 28;
            this.carBillPaymentTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.carBillPaymentTableDgv.Size = new System.Drawing.Size(842, 277);
            this.carBillPaymentTableDgv.TabIndex = 89;
            // 
            // payBtn
            // 
            this.payBtn.BackColor = System.Drawing.Color.Green;
            this.payBtn.FlatAppearance.BorderSize = 0;
            this.payBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.payBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.payBtn.ForeColor = System.Drawing.Color.White;
            this.payBtn.Location = new System.Drawing.Point(671, 400);
            this.payBtn.Name = "payBtn";
            this.payBtn.Size = new System.Drawing.Size(197, 50);
            this.payBtn.TabIndex = 146;
            this.payBtn.Text = "Pay";
            this.payBtn.UseVisualStyleBackColor = false;
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.backBtn.FlatAppearance.BorderSize = 0;
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.backBtn.ForeColor = System.Drawing.Color.White;
            this.backBtn.Location = new System.Drawing.Point(26, 400);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(181, 50);
            this.backBtn.TabIndex = 147;
            this.backBtn.Text = "Back";
            this.backBtn.UseVisualStyleBackColor = false;
            // 
            // carOrderIdTxt
            // 
            this.carOrderIdTxt.Enabled = false;
            this.carOrderIdTxt.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.carOrderIdTxt.Location = new System.Drawing.Point(377, 183);
            this.carOrderIdTxt.Name = "carOrderIdTxt";
            this.carOrderIdTxt.Size = new System.Drawing.Size(324, 37);
            this.carOrderIdTxt.TabIndex = 148;
            // 
            // CarBillPaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.carOrderIdTxt);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.payBtn);
            this.Controls.Add(this.paymentTypeIdCmb);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.amountTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.carBillPaymentTableDgv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CarBillPaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CarBillPaymentForm";
            ((System.ComponentModel.ISupportInitialize)(this.carBillPaymentTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.ComboBox paymentTypeIdCmb;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.TextBox amountTxt;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.DataGridView carBillPaymentTableDgv;
        internal System.Windows.Forms.Button payBtn;
        internal System.Windows.Forms.Button backBtn;
        internal System.Windows.Forms.TextBox carOrderIdTxt;
    }
}