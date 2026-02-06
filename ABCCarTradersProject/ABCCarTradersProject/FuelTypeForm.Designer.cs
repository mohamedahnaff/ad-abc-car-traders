namespace ABCCarTradersProject
{
    partial class FuelTypeForm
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
            this.fuelTypeTableDgv = new System.Windows.Forms.DataGridView();
            this.updateBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.fuelTypeTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.addBtn = new System.Windows.Forms.Button();
            this.fuelTypeIdTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.fuelTypeTableDgv)).BeginInit();
            this.SuspendLayout();
            // 
            // fuelTypeTableDgv
            // 
            this.fuelTypeTableDgv.AllowUserToAddRows = false;
            this.fuelTypeTableDgv.AllowUserToDeleteRows = false;
            this.fuelTypeTableDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.fuelTypeTableDgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.fuelTypeTableDgv.BackgroundColor = System.Drawing.Color.White;
            this.fuelTypeTableDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.fuelTypeTableDgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fuelTypeTableDgv.Location = new System.Drawing.Point(12, 477);
            this.fuelTypeTableDgv.Name = "fuelTypeTableDgv";
            this.fuelTypeTableDgv.ReadOnly = true;
            this.fuelTypeTableDgv.RowHeadersWidth = 62;
            this.fuelTypeTableDgv.RowTemplate.Height = 28;
            this.fuelTypeTableDgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.fuelTypeTableDgv.Size = new System.Drawing.Size(866, 253);
            this.fuelTypeTableDgv.TabIndex = 48;
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.updateBtn.FlatAppearance.BorderSize = 0;
            this.updateBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.updateBtn.ForeColor = System.Drawing.Color.White;
            this.updateBtn.Location = new System.Drawing.Point(240, 358);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(175, 51);
            this.updateBtn.TabIndex = 45;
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
            this.deleteBtn.Location = new System.Drawing.Point(473, 358);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(175, 51);
            this.deleteBtn.TabIndex = 44;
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
            this.clearBtn.Location = new System.Drawing.Point(703, 358);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(175, 51);
            this.clearBtn.TabIndex = 43;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = false;
            // 
            // fuelTypeTxt
            // 
            this.fuelTypeTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.fuelTypeTxt.Location = new System.Drawing.Point(386, 153);
            this.fuelTypeTxt.Name = "fuelTypeTxt";
            this.fuelTypeTxt.Size = new System.Drawing.Size(250, 32);
            this.fuelTypeTxt.TabIndex = 42;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label4.Location = new System.Drawing.Point(233, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 23);
            this.label4.TabIndex = 41;
            this.label4.Text = "Fuel Type: ";
            // 
            // addBtn
            // 
            this.addBtn.BackColor = System.Drawing.Color.LimeGreen;
            this.addBtn.FlatAppearance.BorderSize = 0;
            this.addBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.addBtn.ForeColor = System.Drawing.Color.White;
            this.addBtn.Location = new System.Drawing.Point(12, 358);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(175, 51);
            this.addBtn.TabIndex = 40;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = false;
            // 
            // fuelTypeIdTxt
            // 
            this.fuelTypeIdTxt.Enabled = false;
            this.fuelTypeIdTxt.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.fuelTypeIdTxt.Location = new System.Drawing.Point(386, 94);
            this.fuelTypeIdTxt.Name = "fuelTypeIdTxt";
            this.fuelTypeIdTxt.Size = new System.Drawing.Size(250, 32);
            this.fuelTypeIdTxt.TabIndex = 37;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label1.Location = new System.Drawing.Point(207, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 23);
            this.label1.TabIndex = 36;
            this.label1.Text = "Fuel Type ID: ";
            // 
            // FuelTypeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 789);
            this.Controls.Add(this.fuelTypeTableDgv);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.fuelTypeTxt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.fuelTypeIdTxt);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FuelTypeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FuelTypeForm";
            ((System.ComponentModel.ISupportInitialize)(this.fuelTypeTableDgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.DataGridView fuelTypeTableDgv;
        internal System.Windows.Forms.Button updateBtn;
        internal System.Windows.Forms.Button deleteBtn;
        internal System.Windows.Forms.Button clearBtn;
        internal System.Windows.Forms.TextBox fuelTypeTxt;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Button addBtn;
        internal System.Windows.Forms.TextBox fuelTypeIdTxt;
        internal System.Windows.Forms.Label label1;
    }
}