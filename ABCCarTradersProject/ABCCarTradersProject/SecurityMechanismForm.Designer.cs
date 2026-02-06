namespace ABCCarTradersProject
{
    partial class SecurityMechanismForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.finishSetupBtn = new System.Windows.Forms.Button();
            this.foodTxt = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.placeTxt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.colorTxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(176, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(270, 23);
            this.label2.TabIndex = 45;
            this.label2.Text = "What is your favorite food?";
            // 
            // finishSetupBtn
            // 
            this.finishSetupBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.finishSetupBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.finishSetupBtn.FlatAppearance.BorderSize = 0;
            this.finishSetupBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.finishSetupBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.finishSetupBtn.ForeColor = System.Drawing.Color.White;
            this.finishSetupBtn.Location = new System.Drawing.Point(505, 635);
            this.finishSetupBtn.Name = "finishSetupBtn";
            this.finishSetupBtn.Size = new System.Drawing.Size(250, 60);
            this.finishSetupBtn.TabIndex = 47;
            this.finishSetupBtn.Text = "Finish Setup";
            this.finishSetupBtn.UseVisualStyleBackColor = false;
            // 
            // foodTxt
            // 
            this.foodTxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.foodTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foodTxt.Location = new System.Drawing.Point(180, 211);
            this.foodTxt.Name = "foodTxt";
            this.foodTxt.Size = new System.Drawing.Size(366, 32);
            this.foodTxt.TabIndex = 46;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(73)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(81, 41);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(594, 34);
            this.label12.TabIndex = 44;
            this.label12.Text = "Security Mechanism for Account Recovery";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(176, 268);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(283, 23);
            this.label1.TabIndex = 49;
            this.label1.Text = "What is your favorite place?";
            // 
            // placeTxt
            // 
            this.placeTxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.placeTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.placeTxt.Location = new System.Drawing.Point(180, 305);
            this.placeTxt.Name = "placeTxt";
            this.placeTxt.Size = new System.Drawing.Size(366, 32);
            this.placeTxt.TabIndex = 50;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(176, 358);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(274, 23);
            this.label3.TabIndex = 51;
            this.label3.Text = "What is your favorite color?";
            // 
            // colorTxt
            // 
            this.colorTxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.colorTxt.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colorTxt.Location = new System.Drawing.Point(180, 395);
            this.colorTxt.Name = "colorTxt";
            this.colorTxt.Size = new System.Drawing.Size(366, 32);
            this.colorTxt.TabIndex = 52;
            // 
            // SecurityMechanismForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(767, 707);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.colorTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.placeTxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.finishSetupBtn);
            this.Controls.Add(this.foodTxt);
            this.Controls.Add(this.label12);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SecurityMechanismForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SecurityMechanismForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Button finishSetupBtn;
        internal System.Windows.Forms.TextBox foodTxt;
        private System.Windows.Forms.Label label12;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox placeTxt;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.TextBox colorTxt;
    }
}