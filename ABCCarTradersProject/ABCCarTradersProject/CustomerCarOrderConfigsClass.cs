using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class CustomerCarOrderConfigsClass : DBClass
    {

        public int carOrderId { get; set; }
        public DateTime orderDate { get; set; }
        public decimal totalDiscount { get; set; }
        public decimal grandTotal { get; set; }
        public string units { get; set; }

        public CustomerCarOrderForm carOrderForm { get; set; }

        carBill carBill;

        public CustomerCarOrderConfigsClass(CustomerCarOrderForm _carOrderForm)
        {
            carOrderForm = _carOrderForm;

            viewAll();


            carOrderForm.carOrderTableDgv.CellClick += cellClick;

            carOrderForm.orderDetailsBtn.Click += (object sender, EventArgs e) =>
            {
                carOrderForm.Hide();
                AppClass.formLoadInsidePanel(new CustomerCarOrderDetailForm(carOrderForm.loadPanel, carOrderId, carOrderForm.customerId), carOrderForm.loadPanel);
            };

            carOrderForm.makePaymentBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
            };
            carOrderForm.cancelOrderBtn.Click += (object sender, EventArgs e) =>
            {
                cancelOrder();
                carOrderForm.cancelOrderBtn.Visible = false;
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM CarOrder WHERE customer_id_fk = {carOrderForm.customerId}";
            loadDataInDataGridView(sql, carOrderForm.carOrderTableDgv);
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

                    carOrderId = int.Parse(selectedRow.Cells["car_order_id"].Value.ToString());
                    units = selectedRow.Cells["total_units"].Value.ToString();
                    totalDiscount = decimal.Parse(selectedRow.Cells["total_discount"].Value.ToString());
                    grandTotal = decimal.Parse(selectedRow.Cells["grand_total"].Value.ToString());
                    orderDate = DateTime.Parse(selectedRow.Cells["order_date_time"].Value.ToString());

                    carOrderForm.carOrderIdTxt.Text = carOrderId.ToString();
                    carOrderForm.unitsTxt.Text = units.ToString();
                    carOrderForm.totalDiscountTxt.Text = totalDiscount.ToString();
                    carOrderForm.grandTotalTxt.Text = grandTotal.ToString();
                    carOrderForm.orderDateDatePicker.Text = orderDate.ToString();

                    viewOredrDetail();
                    orderStatus();
                    setUpCancelOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void viewOredrDetail()
        {
            if (string.IsNullOrEmpty(carOrderForm.carOrderIdTxt.Text))
            {
                carOrderForm.orderDetailsBtn.Visible = false;
                carOrderForm.makePaymentBtn.Visible = false;
                carOrderForm.cancelOrderBtn.Visible = false;
            }
            else
            {
                carOrderForm.orderDetailsBtn.Visible = true;
                carOrderForm.makePaymentBtn.Visible = true;
            }
        }

        private void makePayment()
        {
            string sql = $"SELECT * FROM CarBillPayment WHERE car_order_id_fk = {carOrderForm.carOrderIdTxt.Text}";
            DataTable dt = getDataFromDB(sql);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("You already paid!");
            }
            else
            {
                carBill.orderId = carOrderId;
                carBill.amount = grandTotal;
                AppClass.formLoadInsidePanel(new CustomerCarBillPaymentForm(carOrderForm.loadPanel, carBill, carOrderForm.customerId), carOrderForm.loadPanel);
            }
        }

        private string orderStatus()
        {
            string sql = $"SELECT order_status FROM CarOrder CO JOIN OrderStatus OS ON CO.order_status_id_fk = OS.order_status_id WHERE CO.car_order_id = {carOrderId}";
            DataTable dt = getDataFromDB(sql);

            string orderStatus = dt.Rows[0]["order_status"].ToString();
            carOrderForm.orderStatusLbl.Text = orderStatus;
            return orderStatus;
        }

        // Setup the cancel button visible 
        private void setUpCancelOrder()
        {
            string status = orderStatus();

            switch (status)
            {
                case "Delivered":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Cancelled":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Shipping":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Payment pending":
                    carOrderForm.cancelOrderBtn.Visible = true;
                    carOrderForm.makePaymentBtn.Visible = true;
                    break;
                case "Processing":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    break;
                default:
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    break;
            }
        }

        private void cancelOrder()
        {
            string cancelOrderSql = $"UPDATE CarOrder SET order_status_id_fk = 4 WHERE car_order_id = {carOrderForm.carOrderIdTxt.Text}";
            execute(cancelOrderSql, executeType.update);
        }

        private void clearAll()
        {
            carOrderForm.carOrderIdTxt.Clear();
            carOrderForm.grandTotalTxt.Clear();
            carOrderForm.totalDiscountTxt.Clear();
            carOrderForm.grandTotalTxt.Clear();
            carOrderForm.unitsTxt.Clear();
            carOrderForm.orderStatusLbl.Text = "progress...";

            viewOredrDetail();
        }

    }
}
