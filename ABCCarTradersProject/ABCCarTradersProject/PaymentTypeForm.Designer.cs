namespace ABCCarTradersProject
{
    partial class PaymentTypeForm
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
            this.paymentTypeTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.paymentTypeIdTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.paymentTypeTableDgv = new System.Windows.Forms.DataGridView();
            this.updateBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.paymentTypeTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // paymentTypeTxt
            // 
            this.paymentTypeTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.paymentTypeTxt.Location = new System.Drawing.Point(434, 197);
            this.paymentTypeTxt.Name = "paymentTypeTxt";
            this.paymentTypeTxt.Size = new System.Drawing.Size(250, 32);
            this.paymentTypeTxt.TabIndex = 106;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label6.Location = new System.Drawing.Point(217, 200);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 23);
            this.label6.TabIndex = 105;
            this.label6.Text = "Payment Type: ";
            // 
            // paymentTypeIdTxt
            // 
            this.paymentTypeIdTxt.Enabled = false;
            this.paymentTypeIdTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.paymentTypeIdTxt.Location = new System.Drawing.Point(434, 147);
            this.paymentTypeIdTxt.Name = "paymentTypeIdTxt";
            this.paymentTypeIdTxt.Size = new System.Drawing.Size(250, 32);
            this.paymentTypeIdTxt.TabIndex = 104;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label1.Location = new System.Drawing.Point(191, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 23);
            this.label1.TabIndex = 103;
            this.label1.Text = "Payment Type ID: ";
            // 
            // paymentTypeTableDgv
            // 
            this.paymentTypeTableDgv.AllowUserToAddRows = false;
            this.paymentTypeTableDgv.AllowUserToDeleteRows = false;
            this.paymentTypeTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.paymentTypeTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.paymentTypeTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.paymentTypeTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paymentTypeTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.paymentTypeTableDgv.Location = new System.Drawing.Point(37, 503);
            this.paymentTypeTableDgv.Name = "paymentTypeTableDgv";
            this.paymentTypeTableDgv.ReadOnly = true;
            this.paymentTypeTableDgv.RowHeadersWidth = 62;
            this.paymentTypeTableDgv.RowTemplate.Height = 28;
            this.paymentTypeTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.paymentTypeTableDgv.Size = new System.Drawing.Size(818, 248);
            this.paymentTypeTableDgv.TabIndex = 102;
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.updateBtn.FlatAppearance.BorderSize = 0;
            this.updateBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.updateBtn.ForeColor = System.Drawing.Color.White;
            this.updateBtn.Location = new System.Drawing.Point(259, 398);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(151, 50);
            this.updateBtn.TabIndex = 101;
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
            this.deleteBtn.Location = new System.Drawing.Point(481, 398);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(151, 50);
            this.deleteBtn.TabIndex = 100;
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
            this.clearBtn.Location = new System.Drawing.Point(705, 398);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(151, 50);
            this.clearBtn.TabIndex = 99;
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
            this.addBtn.Location = new System.Drawing.Point(38, 398);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(151, 50);
            this.addBtn.TabIndex = 98;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = false;
            // 
            // PaymentTypeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.paymentTypeTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.paymentTypeIdTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.paymentTypeTableDgv);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.addBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PaymentTypeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PaymentTypeForm";
            ((System.ComponentModel.ISupportInitialize)(this.paymentTypeTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.TextBox paymentTypeTxt;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox paymentTypeIdTxt;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.DataGridView paymentTypeTableDgv;
        internal System.Windows.Forms.Button updateBtn;
        internal System.Windows.Forms.Button deleteBtn;
        internal System.Windows.Forms.Button clearBtn;
        internal System.Windows.Forms.Button addBtn;
    }
}