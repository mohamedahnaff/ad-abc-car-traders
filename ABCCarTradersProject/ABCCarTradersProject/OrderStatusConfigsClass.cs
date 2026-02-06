using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class OrderStatusConfigsClass : DBClass
    {

        public int orderStatusId { get; set; }
        public string orderStatus { get; set; }

        public OrderStatusForm orderStatusForm {  get; set; }

        public OrderStatusConfigsClass(OrderStatusForm _orderStatusForm)
        {
            orderStatusForm = _orderStatusForm;
            viewAll();

            orderStatusForm.addBtn.Click += (object sender, EventArgs e) => save();
            orderStatusForm.updateBtn.Click += (object sender, EventArgs e) => update();
            orderStatusForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            orderStatusForm.orderTableTableDgv.CellClick += cellClick;

            orderStatusForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                orderStatusForm.orderStatusIdTxt.Clear();
                orderStatusForm.orderStatusTxt.Clear();
            };

        }

        private void save()
        {
            string sql = $"INSERT INTO OrderStatus VALUES ('{orderStatusForm.orderStatusTxt.Text}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE OrderStatus SET order_status = '{orderStatusForm.orderStatusTxt.Text}' WHERE order_status_id = {orderStatusForm.orderStatusIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM OrderStatus WHERE order_status_id = {orderStatusForm.orderStatusIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM OrderStatus";
            loadDataInDataGridView(sql, orderStatusForm.orderTableTableDgv);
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

                    orderStatusId = int.Parse(selectedRow.Cells["order_status_id"].Value.ToString());
                    orderStatus = selectedRow.Cells["order_status"].Value.ToString();

                    orderStatusForm.orderStatusIdTxt.Text = orderStatusId.ToString();
                    orderStatusForm.orderStatusTxt.Text = orderStatus.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
