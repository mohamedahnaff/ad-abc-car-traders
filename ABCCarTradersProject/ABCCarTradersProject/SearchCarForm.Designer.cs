namespace ABCCarTradersProject
{
    partial class SearchCarForm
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
            this.carImagePicBx = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.searchBoxTxt = new System.Windows.Forms.TextBox();
            this.searchCarIndicator = new System.Windows.Forms.Label();
            this.searchListBx = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.brandLbl = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.modelLbl = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.yearLbl = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.priceLbl = new System.Windows.Forms.Label();
            this.descriptionLbl = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.fuelTypeLbl = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.quantityLbl = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.unitDiscountLbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.createOrderBtn = new System.Windows.Forms.Button();
            this.createOrderPanel = new System.Windows.Forms.Panel();
            this.remainingLbl = new System.Windows.Forms.Label();
            this.selectCartIdLbl = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.orderTotalAmountLbl = new System.Windows.Forms.Label();
            this.removeCartBtn = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.closeOrderBtn = new System.Windows.Forms.Button();
            this.totalAmountLbl = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.totalDiscountLbl = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.carCartDetailTableDgv = new System.Windows.Forms.DataGridView();
            this.grandTotalLbl = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.minusBtn = new System.Windows.Forms.Button();
            this.plusBtn = new System.Windows.Forms.Button();
            this.quantityTxt = new System.Windows.Forms.TextBox();
            this.addToCartBtn = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.colorCmb = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.carImagePicBx)).BeginInit();
            this.createOrderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.carCartDetailTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // carImagePicBx
            // 
            this.carImagePicBx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.carImagePicBx.Location = new System.Drawing.Point(17, 139);
            this.carImagePicBx.Name = "carImagePicBx";
            this.carImagePicBx.Size = new System.Drawing.Size(400, 200);
            this.carImagePicBx.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.carImagePicBx.TabIndex = 132;
            this.carImagePicBx.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 30);
            this.label5.TabIndex = 134;
            this.label5.Text = "Search Car";
            // 
            // searchBoxTxt
            // 
            this.searchBoxTxt.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchBoxTxt.Location = new System.Drawing.Point(17, 63);
            this.searchBoxTxt.Name = "searchBoxTxt";
            this.searchBoxTxt.Size = new System.Drawing.Size(640, 37);
            this.searchBoxTxt.TabIndex = 135;
            // 
            // searchCarIndicator
            // 
            this.searchCarIndicator.AutoSize = true;
            this.searchCarIndicator.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchCarIndicator.ForeColor = System.Drawing.Color.Red;
            this.searchCarIndicator.Location = new System.Drawing.Point(228, 110);
            this.searchCarIndicator.Name = "searchCarIndicator";
            this.searchCarIndicator.Size = new System.Drawing.Size(219, 21);
            this.searchCarIndicator.TabIndex = 137;
            this.searchCarIndicator.Text = "There is no car you entered";
            this.searchCarIndicator.Visible = false;
            // 
            // searchListBx
            // 
            this.searchListBx.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.searchListBx.FormattingEnabled = true;
            this.searchListBx.ItemHeight = 23;
            this.searchListBx.Location = new System.Drawing.Point(17, 106);
            this.searchListBx.Name = "searchListBx";
            this.searchListBx.Size = new System.Drawing.Size(640, 211);
            this.searchListBx.TabIndex = 136;
            this.searchListBx.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(810, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 23);
            this.label1.TabIndex = 138;
            this.label1.Text = "Brand: ";
            // 
            // brandLbl
            // 
            this.brandLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.brandLbl.AutoSize = true;
            this.brandLbl.BackColor = System.Drawing.Color.Transparent;
            this.brandLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandLbl.ForeColor = System.Drawing.Color.Black;
            this.brandLbl.Location = new System.Drawing.Point(903, 27);
            this.brandLbl.Name = "brandLbl";
            this.brandLbl.Size = new System.Drawing.Size(104, 23);
            this.brandLbl.TabIndex = 139;
            this.brandLbl.Text = "Progress...";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(804, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 23);
            this.label4.TabIndex = 140;
            this.label4.Text = "Model: ";
            // 
            // modelLbl
            // 
            this.modelLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.modelLbl.AutoSize = true;
            this.modelLbl.BackColor = System.Drawing.Color.Transparent;
            this.modelLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelLbl.ForeColor = System.Drawing.Color.Black;
            this.modelLbl.Location = new System.Drawing.Point(903, 63);
            this.modelLbl.Name = "modelLbl";
            this.modelLbl.Size = new System.Drawing.Size(104, 23);
            this.modelLbl.TabIndex = 141;
            this.modelLbl.Text = "Progress...";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(822, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 23);
            this.label8.TabIndex = 142;
            this.label8.Text = "Year: ";
            // 
            // yearLbl
            // 
            this.yearLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.yearLbl.AutoSize = true;
            this.yearLbl.BackColor = System.Drawing.Color.Transparent;
            this.yearLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yearLbl.ForeColor = System.Drawing.Color.Black;
            this.yearLbl.Location = new System.Drawing.Point(903, 99);
            this.yearLbl.Name = "yearLbl";
            this.yearLbl.Size = new System.Drawing.Size(104, 23);
            this.yearLbl.TabIndex = 143;
            this.yearLbl.Text = "Progress...";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(818, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 23);
            this.label6.TabIndex = 144;
            this.label6.Text = "Price: ";
            // 
            // priceLbl
            // 
            this.priceLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.priceLbl.AutoSize = true;
            this.priceLbl.BackColor = System.Drawing.Color.Transparent;
            this.priceLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.priceLbl.ForeColor = System.Drawing.Color.Black;
            this.priceLbl.Location = new System.Drawing.Point(903, 171);
            this.priceLbl.Name = "priceLbl";
            this.priceLbl.Size = new System.Drawing.Size(104, 23);
            this.priceLbl.TabIndex = 145;
            this.priceLbl.Text = "Progress...";
            this.priceLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // descriptionLbl
            // 
            this.descriptionLbl.AutoSize = true;
            this.descriptionLbl.BackColor = System.Drawing.Color.Transparent;
            this.descriptionLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionLbl.ForeColor = System.Drawing.Color.Black;
            this.descriptionLbl.Location = new System.Drawing.Point(433, 290);
            this.descriptionLbl.Name = "descriptionLbl";
            this.descriptionLbl.Size = new System.Drawing.Size(104, 23);
            this.descriptionLbl.TabIndex = 147;
            this.descriptionLbl.Text = "Progress...";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(774, 135);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(114, 23);
            this.label9.TabIndex = 148;
            this.label9.Text = "Fuel Type: ";
            // 
            // fuelTypeLbl
            // 
            this.fuelTypeLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fuelTypeLbl.AutoSize = true;
            this.fuelTypeLbl.BackColor = System.Drawing.Color.Transparent;
            this.fuelTypeLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fuelTypeLbl.ForeColor = System.Drawing.Color.Black;
            this.fuelTypeLbl.Location = new System.Drawing.Point(903, 135);
            this.fuelTypeLbl.Name = "fuelTypeLbl";
            this.fuelTypeLbl.Size = new System.Drawing.Size(104, 23);
            this.fuelTypeLbl.TabIndex = 149;
            this.fuelTypeLbl.Text = "Progress...";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(706, 243);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(182, 23);
            this.label7.TabIndex = 154;
            this.label7.Text = "Current Quantity: ";
            // 
            // quantityLbl
            // 
            this.quantityLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.quantityLbl.AutoSize = true;
            this.quantityLbl.BackColor = System.Drawing.Color.Transparent;
            this.quantityLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantityLbl.ForeColor = System.Drawing.Color.Black;
            this.quantityLbl.Location = new System.Drawing.Point(903, 243);
            this.quantityLbl.Name = "quantityLbl";
            this.quantityLbl.Size = new System.Drawing.Size(104, 23);
            this.quantityLbl.TabIndex = 155;
            this.quantityLbl.Text = "Progress...";
            this.quantityLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(740, 207);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 23);
            this.label3.TabIndex = 156;
            this.label3.Text = "Unit Discount: ";
            // 
            // unitDiscountLbl
            // 
            this.unitDiscountLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.unitDiscountLbl.AutoSize = true;
            this.unitDiscountLbl.BackColor = System.Drawing.Color.Transparent;
            this.unitDiscountLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unitDiscountLbl.ForeColor = System.Drawing.Color.Black;
            this.unitDiscountLbl.Location = new System.Drawing.Point(903, 207);
            this.unitDiscountLbl.Name = "unitDiscountLbl";
            this.unitDiscountLbl.Size = new System.Drawing.Size(104, 23);
            this.unitDiscountLbl.TabIndex = 157;
            this.unitDiscountLbl.Text = "Progress...";
            this.unitDiscountLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(433, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 23);
            this.label2.TabIndex = 176;
            this.label2.Text = "Description: ";
            // 
            // createOrderBtn
            // 
            this.createOrderBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.createOrderBtn.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.createOrderBtn.FlatAppearance.BorderSize = 0;
            this.createOrderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createOrderBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.createOrderBtn.ForeColor = System.Drawing.Color.White;
            this.createOrderBtn.Location = new System.Drawing.Point(790, 290);
            this.createOrderBtn.Name = "createOrderBtn";
            this.createOrderBtn.Size = new System.Drawing.Size(235, 49);
            this.createOrderBtn.TabIndex = 181;
            this.createOrderBtn.Text = "Create Order";
            this.createOrderBtn.UseVisualStyleBackColor = false;
            // 
            // createOrderPanel
            // 
            this.createOrderPanel.Controls.Add(this.remainingLbl);
            this.createOrderPanel.Controls.Add(this.selectCartIdLbl);
            this.createOrderPanel.Controls.Add(this.label16);
            this.createOrderPanel.Controls.Add(this.orderTotalAmountLbl);
            this.createOrderPanel.Controls.Add(this.removeCartBtn);
            this.createOrderPanel.Controls.Add(this.label15);
            this.createOrderPanel.Controls.Add(this.closeOrderBtn);
            this.createOrderPanel.Controls.Add(this.totalAmountLbl);
            this.createOrderPanel.Controls.Add(this.label14);
            this.createOrderPanel.Controls.Add(this.totalDiscountLbl);
            this.createOrderPanel.Controls.Add(this.label13);
            this.createOrderPanel.Controls.Add(this.carCartDetailTableDgv);
            this.createOrderPanel.Controls.Add(this.grandTotalLbl);
            this.createOrderPanel.Controls.Add(this.label11);
            this.createOrderPanel.Controls.Add(this.minusBtn);
            this.createOrderPanel.Controls.Add(this.plusBtn);
            this.createOrderPanel.Controls.Add(this.quantityTxt);
            this.createOrderPanel.Controls.Add(this.addToCartBtn);
            this.createOrderPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.createOrderPanel.Location = new System.Drawing.Point(0, 358);
            this.createOrderPanel.Name = "createOrderPanel";
            this.createOrderPanel.Size = new System.Drawing.Size(1060, 363);
            this.createOrderPanel.TabIndex = 182;
            this.createOrderPanel.Visible = false;
            // 
            // remainingLbl
            // 
            this.remainingLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.remainingLbl.AutoSize = true;
            this.remainingLbl.BackColor = System.Drawing.Color.Transparent;
            this.remainingLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.remainingLbl.ForeColor = System.Drawing.Color.Black;
            this.remainingLbl.Location = new System.Drawing.Point(387, 30);
            this.remainingLbl.Name = "remainingLbl";
            this.remainingLbl.Size = new System.Drawing.Size(104, 23);
            this.remainingLbl.TabIndex = 183;
            this.remainingLbl.Text = "Progress...";
            this.remainingLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.remainingLbl.Visible = false;
            // 
            // selectCartIdLbl
            // 
            this.selectCartIdLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectCartIdLbl.AutoSize = true;
            this.selectCartIdLbl.BackColor = System.Drawing.Color.Transparent;
            this.selectCartIdLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectCartIdLbl.ForeColor = System.Drawing.Color.Black;
            this.selectCartIdLbl.Location = new System.Drawing.Point(200, 30);
            this.selectCartIdLbl.Name = "selectCartIdLbl";
            this.selectCartIdLbl.Size = new System.Drawing.Size(104, 23);
            this.selectCartIdLbl.TabIndex = 184;
            this.selectCartIdLbl.Text = "Progress...";
            this.selectCartIdLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(10, 30);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(155, 23);
            this.label16.TabIndex = 183;
            this.label16.Text = "Select Cart ID: ";
            // 
            // orderTotalAmountLbl
            // 
            this.orderTotalAmountLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.orderTotalAmountLbl.AutoSize = true;
            this.orderTotalAmountLbl.BackColor = System.Drawing.Color.Transparent;
            this.orderTotalAmountLbl.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.orderTotalAmountLbl.ForeColor = System.Drawing.Color.Black;
            this.orderTotalAmountLbl.Location = new System.Drawing.Point(261, 320);
            this.orderTotalAmountLbl.Name = "orderTotalAmountLbl";
            this.orderTotalAmountLbl.Size = new System.Drawing.Size(104, 23);
            this.orderTotalAmountLbl.TabIndex = 186;
            this.orderTotalAmountLbl.Text = "Progress...";
            this.orderTotalAmountLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // removeCartBtn
            // 
            this.removeCartBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.removeCartBtn.BackColor = System.Drawing.Color.Maroon;
            this.removeCartBtn.Enabled = false;
            this.removeCartBtn.FlatAppearance.BorderSize = 0;
            this.removeCartBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeCartBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.removeCartBtn.ForeColor = System.Drawing.Color.White;
            this.removeCartBtn.Location = new System.Drawing.Point(528, 19);
            this.removeCartBtn.Name = "removeCartBtn";
            this.removeCartBtn.Size = new System.Drawing.Size(164, 43);
            this.removeCartBtn.TabIndex = 193;
            this.removeCartBtn.Text = "Remove";
            this.removeCartBtn.UseVisualStyleBackColor = false;
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(8, 320);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(211, 23);
            this.label15.TabIndex = 185;
            this.label15.Text = "Order Total Amount: ";
            // 
            // closeOrderBtn
            // 
            this.closeOrderBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.closeOrderBtn.BackColor = System.Drawing.Color.DarkGreen;
            this.closeOrderBtn.Enabled = false;
            this.closeOrderBtn.FlatAppearance.BorderSize = 0;
            this.closeOrderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeOrderBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.closeOrderBtn.ForeColor = System.Drawing.Color.White;
            this.closeOrderBtn.Location = new System.Drawing.Point(505, 304);
            this.closeOrderBtn.Name = "closeOrderBtn";
            this.closeOrderBtn.Size = new System.Drawing.Size(187, 50);
            this.closeOrderBtn.TabIndex = 192;
            this.closeOrderBtn.Text = "Close Order";
            this.closeOrderBtn.UseVisualStyleBackColor = false;
            // 
            // totalAmountLbl
            // 
            this.totalAmountLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.totalAmountLbl.AutoSize = true;
            this.totalAmountLbl.BackColor = System.Drawing.Color.Transparent;
            this.totalAmountLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalAmountLbl.ForeColor = System.Drawing.Color.Black;
            this.totalAmountLbl.Location = new System.Drawing.Point(892, 63);
            this.totalAmountLbl.Name = "totalAmountLbl";
            this.totalAmountLbl.Size = new System.Drawing.Size(104, 23);
            this.totalAmountLbl.TabIndex = 191;
            this.totalAmountLbl.Text = "Progress...";
            this.totalAmountLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(727, 63);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(150, 23);
            this.label14.TabIndex = 190;
            this.label14.Text = "Total Amount: ";
            // 
            // totalDiscountLbl
            // 
            this.totalDiscountLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.totalDiscountLbl.AutoSize = true;
            this.totalDiscountLbl.BackColor = System.Drawing.Color.Transparent;
            this.totalDiscountLbl.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalDiscountLbl.ForeColor = System.Drawing.Color.Black;
            this.totalDiscountLbl.Location = new System.Drawing.Point(892, 101);
            this.totalDiscountLbl.Name = "totalDiscountLbl";
            this.totalDiscountLbl.Size = new System.Drawing.Size(104, 23);
            this.totalDiscountLbl.TabIndex = 189;
            this.totalDiscountLbl.Text = "Progress...";
            this.totalDiscountLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(720, 101);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(157, 23);
            this.label13.TabIndex = 188;
            this.label13.Text = "Total Discount: ";
            // 
            // carCartDetailTableDgv
            // 
            this.carCartDetailTableDgv.AllowUserToAddRows = false;
            this.carCartDetailTableDgv.AllowUserToDeleteRows = false;
            this.carCartDetailTableDgv.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.carCartDetailTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.carCartDetailTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.carCartDetailTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.carCartDetailTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.carCartDetailTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.carCartDetailTableDgv.Location = new System.Drawing.Point(12, 75);
            this.carCartDetailTableDgv.Name = "carCartDetailTableDgv";
            this.carCartDetailTableDgv.ReadOnly = true;
            this.carCartDetailTableDgv.RowHeadersWidth = 62;
            this.carCartDetailTableDgv.RowTemplate.Height = 28;
            this.carCartDetailTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.carCartDetailTableDgv.Size = new System.Drawing.Size(680, 223);
            this.carCartDetailTableDgv.TabIndex = 187;
            // 
            // grandTotalLbl
            // 
            this.grandTotalLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grandTotalLbl.AutoSize = true;
            this.grandTotalLbl.BackColor = System.Drawing.Color.Transparent;
            this.grandTotalLbl.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.grandTotalLbl.ForeColor = System.Drawing.Color.Black;
            this.grandTotalLbl.Location = new System.Drawing.Point(892, 139);
            this.grandTotalLbl.Name = "grandTotalLbl";
            this.grandTotalLbl.Size = new System.Drawing.Size(104, 23);
            this.grandTotalLbl.TabIndex = 186;
            this.grandTotalLbl.Text = "Progress...";
            this.grandTotalLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(743, 139);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(134, 23);
            this.label11.TabIndex = 185;
            this.label11.Text = "Grand Total: ";
            // 
            // minusBtn
            // 
            this.minusBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.minusBtn.BackColor = System.Drawing.Color.White;
            this.minusBtn.Enabled = false;
            this.minusBtn.FlatAppearance.BorderSize = 0;
            this.minusBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minusBtn.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minusBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.minusBtn.Location = new System.Drawing.Point(790, 197);
            this.minusBtn.Name = "minusBtn";
            this.minusBtn.Size = new System.Drawing.Size(40, 50);
            this.minusBtn.TabIndex = 184;
            this.minusBtn.Text = "-";
            this.minusBtn.UseVisualStyleBackColor = false;
            // 
            // plusBtn
            // 
            this.plusBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.plusBtn.BackColor = System.Drawing.Color.White;
            this.plusBtn.Enabled = false;
            this.plusBtn.FlatAppearance.BorderSize = 0;
            this.plusBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.plusBtn.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plusBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.plusBtn.Location = new System.Drawing.Point(966, 197);
            this.plusBtn.Name = "plusBtn";
            this.plusBtn.Size = new System.Drawing.Size(40, 50);
            this.plusBtn.TabIndex = 183;
            this.plusBtn.Text = "+";
            this.plusBtn.UseVisualStyleBackColor = false;
            // 
            // quantityTxt
            // 
            this.quantityTxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.quantityTxt.Enabled = false;
            this.quantityTxt.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantityTxt.Location = new System.Drawing.Point(836, 204);
            this.quantityTxt.Name = "quantityTxt";
            this.quantityTxt.Size = new System.Drawing.Size(124, 37);
            this.quantityTxt.TabIndex = 182;
            this.quantityTxt.Text = "0";
            this.quantityTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // addToCartBtn
            // 
            this.addToCartBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.addToCartBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.addToCartBtn.Enabled = false;
            this.addToCartBtn.FlatAppearance.BorderSize = 0;
            this.addToCartBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addToCartBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.addToCartBtn.ForeColor = System.Drawing.Color.White;
            this.addToCartBtn.Location = new System.Drawing.Point(799, 259);
            this.addToCartBtn.Name = "addToCartBtn";
            this.addToCartBtn.Size = new System.Drawing.Size(197, 39);
            this.addToCartBtn.TabIndex = 181;
            this.addToCartBtn.Text = "Add to Cart";
            this.addToCartBtn.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(433, 158);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(141, 23);
            this.label10.TabIndex = 158;
            this.label10.Text = "Select Color: ";
            // 
            // colorCmb
            // 
            this.colorCmb.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colorCmb.FormattingEnabled = true;
            this.colorCmb.ImeMode = System.Windows.Forms.ImeMode.AlphaFull;
            this.colorCmb.Location = new System.Drawing.Point(437, 194);
            this.colorCmb.Name = "colorCmb";
            this.colorCmb.Size = new System.Drawing.Size(203, 31);
            this.colorCmb.TabIndex = 159;
            this.colorCmb.Text = "Select Color";
            // 
            // SearchCarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1060, 721);
            this.Controls.Add(this.searchCarIndicator);
            this.Controls.Add(this.searchListBx);
            this.Controls.Add(this.createOrderPanel);
            this.Controls.Add(this.createOrderBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.colorCmb);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.unitDiscountLbl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.quantityLbl);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.fuelTypeLbl);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.descriptionLbl);
            this.Controls.Add(this.priceLbl);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.yearLbl);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.modelLbl);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.brandLbl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.searchBoxTxt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.carImagePicBx);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SearchCarForm";
            this.Text = "SearchCarForm";
            ((System.ComponentModel.ISupportInitialize)(this.carImagePicBx)).EndInit();
            this.createOrderPanel.ResumeLayout(false);
            this.createOrderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.carCartDetailTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.PictureBox carImagePicBx;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox searchBoxTxt;
        internal System.Windows.Forms.Label searchCarIndicator;
        internal System.Windows.Forms.ListBox searchListBx;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label brandLbl;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label modelLbl;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label yearLbl;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label priceLbl;
        internal System.Windows.Forms.Label descriptionLbl;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Label fuelTypeLbl;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label quantityLbl;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label unitDiscountLbl;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Button createOrderBtn;
        internal System.Windows.Forms.Panel createOrderPanel;
        internal System.Windows.Forms.Label totalAmountLbl;
        internal System.Windows.Forms.Label label14;
        internal System.Windows.Forms.Label totalDiscountLbl;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.DataGridView carCartDetailTableDgv;
        internal System.Windows.Forms.Label grandTotalLbl;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Button minusBtn;
        internal System.Windows.Forms.Button plusBtn;
        internal System.Windows.Forms.TextBox quantityTxt;
        internal System.Windows.Forms.Button addToCartBtn;
        internal System.Windows.Forms.Button closeOrderBtn;
        internal System.Windows.Forms.Button removeCartBtn;
        internal System.Windows.Forms.Label orderTotalAmountLbl;
        internal System.Windows.Forms.Label label15;
        internal System.Windows.Forms.Label selectCartIdLbl;
        internal System.Windows.Forms.Label label16;
        internal System.Windows.Forms.Label remainingLbl;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.ComboBox colorCmb;
    }
}