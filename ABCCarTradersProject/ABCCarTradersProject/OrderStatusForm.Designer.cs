namespace ABCCarTradersProject
{
    partial class OrderStatusForm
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
            this.orderStatusTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.orderStatusIdTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.orderTableTableDgv = new System.Windows.Forms.DataGridView();
            this.updateBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.orderTableTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // orderStatusTxt
            // 
            this.orderStatusTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.orderStatusTxt.Location = new System.Drawing.Point(428, 193);
            this.orderStatusTxt.Name = "orderStatusTxt";
            this.orderStatusTxt.Size = new System.Drawing.Size(250, 32);
            this.orderStatusTxt.TabIndex = 96;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label6.Location = new System.Drawing.Point(242, 196);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 23);
            this.label6.TabIndex = 95;
            this.label6.Text = "Order Status: ";
            // 
            // orderStatusIdTxt
            // 
            this.orderStatusIdTxt.Enabled = false;
            this.orderStatusIdTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.orderStatusIdTxt.Location = new System.Drawing.Point(428, 143);
            this.orderStatusIdTxt.Name = "orderStatusIdTxt";
            this.orderStatusIdTxt.Size = new System.Drawing.Size(250, 32);
            this.orderStatusIdTxt.TabIndex = 91;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label1.Location = new System.Drawing.Point(216, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 23);
            this.label1.TabIndex = 90;
            this.label1.Text = "Order Status ID: ";
            // 
            // orderTableTableDgv
            // 
            this.orderTableTableDgv.AllowUserToAddRows = false;
            this.orderTableTableDgv.AllowUserToDeleteRows = false;
            this.orderTableTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.orderTableTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.orderTableTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.orderTableTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderTableTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.orderTableTableDgv.Location = new System.Drawing.Point(28, 485);
            this.orderTableTableDgv.Name = "orderTableTableDgv";
            this.orderTableTableDgv.ReadOnly = true;
            this.orderTableTableDgv.RowHeadersWidth = 62;
            this.orderTableTableDgv.RowTemplate.Height = 28;
            this.orderTableTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.orderTableTableDgv.Size = new System.Drawing.Size(843, 264);
            this.orderTableTableDgv.TabIndex = 89;
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.updateBtn.FlatAppearance.BorderSize = 0;
            this.updateBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.updateBtn.ForeColor = System.Drawing.Color.White;
            this.updateBtn.Location = new System.Drawing.Point(247, 409);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(175, 50);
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
            this.deleteBtn.Location = new System.Drawing.Point(477, 409);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(175, 50);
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
            this.clearBtn.Location = new System.Drawing.Point(696, 409);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(175, 50);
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
            this.addBtn.Location = new System.Drawing.Point(28, 409);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(175, 50);
            this.addBtn.TabIndex = 85;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = false;
            // 
            // OrderStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.orderStatusTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.orderStatusIdTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.orderTableTableDgv);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.addBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OrderStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrderStatusForm";
            ((System.ComponentModel.ISupportInitialize)(this.orderTableTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.TextBox orderStatusTxt;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox orderStatusIdTxt;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.DataGridView orderTableTableDgv;
        internal System.Windows.Forms.Button updateBtn;
        internal System.Windows.Forms.Button deleteBtn;
        internal System.Windows.Forms.Button clearBtn;
        internal System.Windows.Forms.Button addBtn;
    }
}