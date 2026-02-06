namespace ABCCarTradersProject
{
    partial class CustomerCarOrderForm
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
            this.orderStatusLbl = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cancelOrderBtn = new System.Windows.Forms.Button();
            this.makePaymentBtn = new System.Windows.Forms.Button();
            this.unitsTxt = new System.Windows.Forms.TextBox();
            this.orderDetailsBtn = new System.Windows.Forms.Button();
            this.grandTotalTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.totalDiscountTxt = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.orderDateDatePicker = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.carOrderIdTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.carOrderTableDgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.carOrderTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // orderStatusLbl
            // 
            this.orderStatusLbl.AutoSize = true;
            this.orderStatusLbl.Font = new System.Drawing.Font("Century Gothic", 8F);
            this.orderStatusLbl.Location = new System.Drawing.Point(968, 74);
            this.orderStatusLbl.Name = "orderStatusLbl";
            this.orderStatusLbl.Size = new System.Drawing.Size(84, 21);
            this.orderStatusLbl.TabIndex = 169;
            this.orderStatusLbl.Text = "Progress...";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(967, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(153, 28);
            this.label5.TabIndex = 168;
            this.label5.Text = "Order Status";
            // 
            // cancelOrderBtn
            // 
            this.cancelOrderBtn.BackColor = System.Drawing.Color.Maroon;
            this.cancelOrderBtn.FlatAppearance.BorderSize = 0;
            this.cancelOrderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelOrderBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.cancelOrderBtn.ForeColor = System.Drawing.Color.White;
            this.cancelOrderBtn.Location = new System.Drawing.Point(973, 216);
            this.cancelOrderBtn.Name = "cancelOrderBtn";
            this.cancelOrderBtn.Size = new System.Drawing.Size(197, 50);
            this.cancelOrderBtn.TabIndex = 167;
            this.cancelOrderBtn.Text = "Cancel Order";
            this.cancelOrderBtn.UseVisualStyleBackColor = false;
            this.cancelOrderBtn.Visible = false;
            // 
            // makePaymentBtn
            // 
            this.makePaymentBtn.BackColor = System.Drawing.Color.Green;
            this.makePaymentBtn.FlatAppearance.BorderSize = 0;
            this.makePaymentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.makePaymentBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.makePaymentBtn.ForeColor = System.Drawing.Color.White;
            this.makePaymentBtn.Location = new System.Drawing.Point(972, 272);
            this.makePaymentBtn.Name = "makePaymentBtn";
            this.makePaymentBtn.Size = new System.Drawing.Size(197, 50);
            this.makePaymentBtn.TabIndex = 166;
            this.makePaymentBtn.Text = "Make Payment";
            this.makePaymentBtn.UseVisualStyleBackColor = false;
            this.makePaymentBtn.Visible = false;
            // 
            // unitsTxt
            // 
            this.unitsTxt.Enabled = false;
            this.unitsTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unitsTxt.Location = new System.Drawing.Point(267, 122);
            this.unitsTxt.Name = "unitsTxt";
            this.unitsTxt.Size = new System.Drawing.Size(411, 32);
            this.unitsTxt.TabIndex = 165;
            // 
            // orderDetailsBtn
            // 
            this.orderDetailsBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.orderDetailsBtn.FlatAppearance.BorderSize = 0;
            this.orderDetailsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.orderDetailsBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.orderDetailsBtn.ForeColor = System.Drawing.Color.White;
            this.orderDetailsBtn.Location = new System.Drawing.Point(972, 160);
            this.orderDetailsBtn.Name = "orderDetailsBtn";
            this.orderDetailsBtn.Size = new System.Drawing.Size(197, 50);
            this.orderDetailsBtn.TabIndex = 164;
            this.orderDetailsBtn.Text = "Order Details";
            this.orderDetailsBtn.UseVisualStyleBackColor = false;
            this.orderDetailsBtn.Visible = false;
            // 
            // grandTotalTxt
            // 
            this.grandTotalTxt.Enabled = false;
            this.grandTotalTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grandTotalTxt.Location = new System.Drawing.Point(267, 222);
            this.grandTotalTxt.Name = "grandTotalTxt";
            this.grandTotalTxt.Size = new System.Drawing.Size(411, 32);
            this.grandTotalTxt.TabIndex = 163;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(107, 225);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 23);
            this.label4.TabIndex = 162;
            this.label4.Text = "Grand Total: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(180, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 23);
            this.label2.TabIndex = 157;
            this.label2.Text = "Units: ";
            // 
            // totalDiscountTxt
            // 
            this.totalDiscountTxt.Enabled = false;
            this.totalDiscountTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalDiscountTxt.Location = new System.Drawing.Point(267, 173);
            this.totalDiscountTxt.Name = "totalDiscountTxt";
            this.totalDiscountTxt.Size = new System.Drawing.Size(411, 32);
            this.totalDiscountTxt.TabIndex = 156;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(87, 176);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(157, 23);
            this.label9.TabIndex = 155;
            this.label9.Text = "Total Discount: ";
            // 
            // orderDateDatePicker
            // 
            this.orderDateDatePicker.Enabled = false;
            this.orderDateDatePicker.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderDateDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.orderDateDatePicker.Location = new System.Drawing.Point(267, 273);
            this.orderDateDatePicker.Name = "orderDateDatePicker";
            this.orderDateDatePicker.Size = new System.Drawing.Size(411, 32);
            this.orderDateDatePicker.TabIndex = 153;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(112, 278);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(132, 23);
            this.label7.TabIndex = 154;
            this.label7.Text = "Order Date: ";
            // 
            // carOrderIdTxt
            // 
            this.carOrderIdTxt.Enabled = false;
            this.carOrderIdTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carOrderIdTxt.Location = new System.Drawing.Point(267, 73);
            this.carOrderIdTxt.Name = "carOrderIdTxt";
            this.carOrderIdTxt.Size = new System.Drawing.Size(411, 32);
            this.carOrderIdTxt.TabIndex = 152;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(99, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 23);
            this.label1.TabIndex = 151;
            this.label1.Text = "Car Order ID: ";
            // 
            // carOrderTableDgv
            // 
            this.carOrderTableDgv.AllowUserToAddRows = false;
            this.carOrderTableDgv.AllowUserToDeleteRows = false;
            this.carOrderTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.carOrderTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.carOrderTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.carOrderTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.carOrderTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.carOrderTableDgv.Location = new System.Drawing.Point(12, 353);
            this.carOrderTableDgv.Name = "carOrderTableDgv";
            this.carOrderTableDgv.ReadOnly = true;
            this.carOrderTableDgv.RowHeadersWidth = 62;
            this.carOrderTableDgv.RowTemplate.Height = 28;
            this.carOrderTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.carOrderTableDgv.Size = new System.Drawing.Size(1176, 331);
            this.carOrderTableDgv.TabIndex = 150;
            // 
            // CustomerCarOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.orderStatusLbl);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cancelOrderBtn);
            this.Controls.Add(this.makePaymentBtn);
            this.Controls.Add(this.unitsTxt);
            this.Controls.Add(this.orderDetailsBtn);
            this.Controls.Add(this.grandTotalTxt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.totalDiscountTxt);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.orderDateDatePicker);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.carOrderIdTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.carOrderTableDgv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerCarOrderForm";
            this.Text = "CustomerCarOrderForm";
            ((System.ComponentModel.ISupportInitialize)(this.carOrderTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label orderStatusLbl;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Button cancelOrderBtn;
        internal System.Windows.Forms.Button makePaymentBtn;
        internal System.Windows.Forms.TextBox unitsTxt;
        internal System.Windows.Forms.Button orderDetailsBtn;
        internal System.Windows.Forms.TextBox grandTotalTxt;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox totalDiscountTxt;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.DateTimePicker orderDateDatePicker;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox carOrderIdTxt;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.DataGridView carOrderTableDgv;
    }
}