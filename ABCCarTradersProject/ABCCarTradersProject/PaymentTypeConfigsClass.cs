using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class PaymentTypeConfigsClass : DBClass
    {

        public int paymentTypeId { get; set; }
        public string paymentType { get; set; }

        public PaymentTypeForm paymentTypeForm { get; set; }

        public PaymentTypeConfigsClass(PaymentTypeForm _paymentTypeForm)
        {
            paymentTypeForm = _paymentTypeForm;
            viewAll();

            paymentTypeForm.addBtn.Click += (object sender, EventArgs e) => save();
            paymentTypeForm.updateBtn.Click += (object sender, EventArgs e) => update();
            paymentTypeForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            paymentTypeForm.paymentTypeTableDgv.CellClick += cellClick;

            paymentTypeForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                paymentTypeForm.paymentTypeIdTxt.Clear();
                paymentTypeForm.paymentTypeTxt.Clear();
            };
        }

        private void save()
        {
            string sql = $"INSERT INTO PaymentType VALUES ('{paymentTypeForm.paymentTypeTxt.Text}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE PaymentType SET payment_type = '{paymentTypeForm.paymentTypeTxt.Text}' WHERE payment_type_id = {paymentTypeForm.paymentTypeIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM PaymentType WHERE payment_type_id = {paymentTypeForm.paymentTypeIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM PaymentType";
            loadDataInDataGridView(sql, paymentTypeForm.paymentTypeTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            try
            {
                if (rowIndex > -1)
                {
                    DataGridView dgv = (DataGridView)sender;
                    DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                    paymentTypeId = int.Parse(selectedRow.Cells["payment_type_id"].Value.ToString());
                    paymentType = selectedRow.Cells["payment_type"].Value.ToString();

                    paymentTypeForm.paymentTypeIdTxt.Text = paymentTypeId.ToString();
                    paymentTypeForm.paymentTypeTxt.Text = paymentType.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
