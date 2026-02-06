namespace ABCCarTradersProject
{
    partial class CustomerAccountForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerAccountForm));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.minimizeLbl = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.exitLbl = new System.Windows.Forms.Label();
            this.passwordIndicatorLbl = new System.Windows.Forms.Label();
            this.usernameIndicatorLbl = new System.Windows.Forms.Label();
            this.validationIndicatorLbl = new System.Windows.Forms.Label();
            this.backBtn = new System.Windows.Forms.Button();
            this.createAccountBtn = new System.Windows.Forms.Button();
            this.passwordTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.usernameTxt = new System.Windows.Forms.TextBox();
            this.titleNameLbl = new System.Windows.Forms.Label();
            this.confirmPasswordIndicatorLbl = new System.Windows.Forms.Label();
            this.confirmPasswordTxt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 201);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 23);
            this.label1.TabIndex = 23;
            this.label1.Text = "Username";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.minimizeLbl);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.exitLbl);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(400, 97);
            this.panel1.TabIndex = 21;
            // 
            // minimizeLbl
            // 
            this.minimizeLbl.AutoSize = true;
            this.minimizeLbl.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Bold);
            this.minimizeLbl.ForeColor = System.Drawing.Color.White;
            this.minimizeLbl.Location = new System.Drawing.Point(312, 7);
            this.minimizeLbl.Name = "minimizeLbl";
            this.minimizeLbl.Size = new System.Drawing.Size(30, 33);
            this.minimizeLbl.TabIndex = 7;
            this.minimizeLbl.Text = "_";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 89);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // exitLbl
            // 
            this.exitLbl.AutoSize = true;
            this.exitLbl.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Bold);
            this.exitLbl.ForeColor = System.Drawing.Color.Red;
            this.exitLbl.Location = new System.Drawing.Point(349, 7);
            this.exitLbl.Name = "exitLbl";
            this.exitLbl.Size = new System.Drawing.Size(44, 48);
            this.exitLbl.TabIndex = 6;
            this.exitLbl.Text = "X";
            // 
            // passwordIndicatorLbl
            // 
            this.passwordIndicatorLbl.AutoSize = true;
            this.passwordIndicatorLbl.Font = new System.Drawing.Font("Century Schoolbook", 5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordIndicatorLbl.ForeColor = System.Drawing.Color.Red;
            this.passwordIndicatorLbl.Location = new System.Drawing.Point(73, 361);
            this.passwordIndicatorLbl.Name = "passwordIndicatorLbl";
            this.passwordIndicatorLbl.Size = new System.Drawing.Size(99, 15);
            this.passwordIndicatorLbl.TabIndex = 33;
            this.passwordIndicatorLbl.Text = "Enter the password";
            this.passwordIndicatorLbl.Visible = false;
            // 
            // usernameIndicatorLbl
            // 
            this.usernameIndicatorLbl.AutoSize = true;
            this.usernameIndicatorLbl.Font = new System.Drawing.Font("Century Schoolbook", 5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameIndicatorLbl.ForeColor = System.Drawing.Color.Red;
            this.usernameIndicatorLbl.Location = new System.Drawing.Point(73, 264);
            this.usernameIndicatorLbl.Name = "usernameIndicatorLbl";
            this.usernameIndicatorLbl.Size = new System.Drawing.Size(100, 15);
            this.usernameIndicatorLbl.TabIndex = 32;
            this.usernameIndicatorLbl.Text = "Enter the username";
            this.usernameIndicatorLbl.Visible = false;
            // 
            // validationIndicatorLbl
            // 
            this.validationIndicatorLbl.AutoSize = true;
            this.validationIndicatorLbl.Font = new System.Drawing.Font("Century Schoolbook", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.validationIndicatorLbl.ForeColor = System.Drawing.Color.Red;
            this.validationIndicatorLbl.Location = new System.Drawing.Point(69, 514);
            this.validationIndicatorLbl.Name = "validationIndicatorLbl";
            this.validationIndicatorLbl.Size = new System.Drawing.Size(262, 16);
            this.validationIndicatorLbl.TabIndex = 31;
            this.validationIndicatorLbl.Text = "Password not matched with confirm password";
            this.validationIndicatorLbl.Visible = false;
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.White;
            this.backBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backBtn.FlatAppearance.BorderSize = 2;
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.backBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.backBtn.Location = new System.Drawing.Point(74, 619);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(250, 60);
            this.backBtn.TabIndex = 28;
            this.backBtn.Text = "Back";
            this.backBtn.UseVisualStyleBackColor = false;
            // 
            // createAccountBtn
            // 
            this.createAccountBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.createAccountBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createAccountBtn.FlatAppearance.BorderSize = 0;
            this.createAccountBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createAccountBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.createAccountBtn.ForeColor = System.Drawing.Color.White;
            this.createAccountBtn.Location = new System.Drawing.Point(74, 543);
            this.createAccountBtn.Name = "createAccountBtn";
            this.createAccountBtn.Size = new System.Drawing.Size(250, 60);
            this.createAccountBtn.TabIndex = 27;
            this.createAccountBtn.Text = "Create Account";
            this.createAccountBtn.UseVisualStyleBackColor = false;
            // 
            // passwordTxt
            // 
            this.passwordTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordTxt.Location = new System.Drawing.Point(74, 324);
            this.passwordTxt.Name = "passwordTxt";
            this.passwordTxt.Size = new System.Drawing.Size(250, 32);
            this.passwordTxt.TabIndex = 26;
            this.passwordTxt.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(70, 298);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 23);
            this.label4.TabIndex = 25;
            this.label4.Text = "Password";
            // 
            // usernameTxt
            // 
            this.usernameTxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameTxt.Location = new System.Drawing.Point(74, 228);
            this.usernameTxt.Name = "usernameTxt";
            this.usernameTxt.Size = new System.Drawing.Size(250, 32);
            this.usernameTxt.TabIndex = 24;
            // 
            // titleNameLbl
            // 
            this.titleNameLbl.AutoSize = true;
            this.titleNameLbl.BackColor = System.Drawing.Color.Transparent;
            this.titleNameLbl.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleNameLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.titleNameLbl.Location = new System.Drawing.Point(54, 121);
            this.titleNameLbl.Name = "titleNameLbl";
            this.titleNameLbl.Size = new System.Drawing.Size(301, 43);
            this.titleNameLbl.TabIndex = 22;
            this.titleNameLbl.Text = "Create Account";
            // 
            // confirmPasswordIndicatorLbl
            // 
            this.confirmPasswordIndicatorLbl.AutoSize = true;
            this.confirmPasswordIndicatorLbl.Font = new System.Drawing.Font("Century Schoolbook", 5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmPasswordIndicatorLbl.ForeColor = System.Drawing.Color.Red;
            this.confirmPasswordIndicatorLbl.Location = new System.Drawing.Point(75, 457);
            this.confirmPasswordIndicatorLbl.Name = "confirmPasswordIndicatorLbl";
            this.confirmPasswordIndicatorLbl.Size = new System.Drawing.Size(99, 15);
            this.confirmPasswordIndicatorLbl.TabIndex = 36;
            this.confirmPasswordIndicatorLbl.Text = "Enter the password";
            this.confirmPasswordIndicatorLbl.Visible = false;
            // 
            // confirmPasswordTxt
            // 
            this.confirmPasswordTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmPasswordTxt.Location = new System.Drawing.Point(76, 420);
            this.confirmPasswordTxt.Name = "confirmPasswordTxt";
            this.confirmPasswordTxt.Size = new System.Drawing.Size(250, 32);
            this.confirmPasswordTxt.TabIndex = 35;
            this.confirmPasswordTxt.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(72, 394);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 23);
            this.label3.TabIndex = 34;
            this.label3.Text = "Confirm Password";
            // 
            // CustomerAccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(400, 700);
            this.Controls.Add(this.confirmPasswordIndicatorLbl);
            this.Controls.Add(this.confirmPasswordTxt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.passwordIndicatorLbl);
            this.Controls.Add(this.usernameIndicatorLbl);
            this.Controls.Add(this.validationIndicatorLbl);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.createAccountBtn);
            this.Controls.Add(this.passwordTxt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.usernameTxt);
            this.Controls.Add(this.titleNameLbl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CustomerAccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerAccountForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Label minimizeLbl;
        private System.Windows.Forms.PictureBox pictureBox1;
        internal System.Windows.Forms.Label exitLbl;
        internal System.Windows.Forms.Label passwordIndicatorLbl;
        internal System.Windows.Forms.Label usernameIndicatorLbl;
        internal System.Windows.Forms.Label validationIndicatorLbl;
        internal System.Windows.Forms.Button backBtn;
        internal System.Windows.Forms.Button createAccountBtn;
        internal System.Windows.Forms.TextBox passwordTxt;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox usernameTxt;
        private System.Windows.Forms.Label titleNameLbl;
        internal System.Windows.Forms.Label confirmPasswordIndicatorLbl;
        internal System.Windows.Forms.TextBox confirmPasswordTxt;
        internal System.Windows.Forms.Label label3;
    }
}