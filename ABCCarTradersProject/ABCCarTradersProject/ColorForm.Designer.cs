namespace ABCCarTradersProject
{
    partial class ColorForm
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
            this.colorCodeTxt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.colorTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.colorIdTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.colorTableDgv = new System.Windows.Forms.DataGridView();
            this.updateBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.colorTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // colorCodeTxt
            // 
            this.colorCodeTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.colorCodeTxt.Location = new System.Drawing.Point(372, 183);
            this.colorCodeTxt.Name = "colorCodeTxt";
            this.colorCodeTxt.Size = new System.Drawing.Size(310, 32);
            this.colorCodeTxt.TabIndex = 99;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label7.Location = new System.Drawing.Point(182, 186);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 23);
            this.label7.TabIndex = 97;
            this.label7.Text = "Color Code: ";
            // 
            // colorTxt
            // 
            this.colorTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.colorTxt.Location = new System.Drawing.Point(372, 133);
            this.colorTxt.Name = "colorTxt";
            this.colorTxt.Size = new System.Drawing.Size(310, 32);
            this.colorTxt.TabIndex = 96;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label6.Location = new System.Drawing.Point(244, 136);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 23);
            this.label6.TabIndex = 95;
            this.label6.Text = "Color: ";
            // 
            // colorIdTxt
            // 
            this.colorIdTxt.Enabled = false;
            this.colorIdTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.colorIdTxt.Location = new System.Drawing.Point(372, 83);
            this.colorIdTxt.Name = "colorIdTxt";
            this.colorIdTxt.Size = new System.Drawing.Size(310, 32);
            this.colorIdTxt.TabIndex = 91;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label1.Location = new System.Drawing.Point(218, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 90;
            this.label1.Text = "Color ID: ";
            // 
            // colorTableDgv
            // 
            this.colorTableDgv.AllowUserToAddRows = false;
            this.colorTableDgv.AllowUserToDeleteRows = false;
            this.colorTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.colorTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.colorTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.colorTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.colorTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.colorTableDgv.Location = new System.Drawing.Point(35, 430);
            this.colorTableDgv.Name = "colorTableDgv";
            this.colorTableDgv.ReadOnly = true;
            this.colorTableDgv.RowHeadersWidth = 62;
            this.colorTableDgv.RowTemplate.Height = 28;
            this.colorTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.colorTableDgv.Size = new System.Drawing.Size(825, 290);
            this.colorTableDgv.TabIndex = 89;
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.updateBtn.FlatAppearance.BorderSize = 0;
            this.updateBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.updateBtn.ForeColor = System.Drawing.Color.White;
            this.updateBtn.Location = new System.Drawing.Point(255, 321);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(158, 50);
            this.updateBtn.TabIndex = 88;
            this.updateBtn.Text = "Update";
            this.updateBtn.UseVisualStyleBackColor = false;
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.Red;
            this.deleteBtn.FlatAppearance.BorderSize = 0;
            this.deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.deleteBtn.ForeColor = System.Drawing.Color.White;
            this.deleteBtn.Location = new System.Drawing.Point(476, 321);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(158, 50);
            this.deleteBtn.TabIndex = 87;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = false;
            // 
            // clearBtn
            // 
            this.clearBtn.BackColor = System.Drawing.Color.Orchid;
            this.clearBtn.FlatAppearance.BorderSize = 0;
            this.clearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.clearBtn.ForeColor = System.Drawing.Color.White;
            this.clearBtn.Location = new System.Drawing.Point(702, 321);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(158, 50);
            this.clearBtn.TabIndex = 86;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = false;
            // 
            // addBtn
            // 
            this.addBtn.BackColor = System.Drawing.Color.LimeGreen;
            this.addBtn.FlatAppearance.BorderSize = 0;
            this.addBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.addBtn.ForeColor = System.Drawing.Color.White;
            this.addBtn.Location = new System.Drawing.Point(35, 321);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(158, 50);
            this.addBtn.TabIndex = 85;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = false;
            // 
            // ColorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.colorCodeTxt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.colorTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.colorIdTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.colorTableDgv);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.addBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ColorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ColorForm";
            ((System.ComponentModel.ISupportInitialize)(this.colorTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.TextBox colorCodeTxt;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox colorTxt;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox colorIdTxt;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.DataGridView colorTableDgv;
        internal System.Windows.Forms.Button updateBtn;
        internal System.Windows.Forms.Button deleteBtn;
        internal System.Windows.Forms.Button clearBtn;
        internal System.Windows.Forms.Button addBtn;
    }
}