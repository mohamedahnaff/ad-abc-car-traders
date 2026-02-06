using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{

    // Enum function for make bill fro order
    public struct carBill
    {
        public int orderId;
        public decimal amount;
    }

    class CarOrderConfigsClass : DBClass
    {

        public int carOrderId { get; set; }
        public DateTime orderDate { get; set; }
        public decimal totalDiscount { get; set; }
        public decimal grandTotal { get; set; }
        public string units { get; set; }

        public CarOrderForm carOrderForm {  get; set; }

        carBill carBill;

        public CarOrderConfigsClass(CarOrderForm _carOrderForm)
        {
            carOrderForm = _carOrderForm;
            viewAll();

            carOrderForm.carOrderTableDgv.CellClick += cellClick;

            carOrderForm.orderDetailsBtn.Click += (object sender, EventArgs e) =>
            {
                carOrderForm.Hide();
                AppClass.formLoadInsidePanel(new CarOrderDetailForm(carOrderId, carOrderForm.loadPanel), carOrderForm.loadPanel);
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
            carOrderForm.deliverBtn.Click += (object sender, EventArgs e) =>
            {
                deliverOrder();
                carOrderForm.deliverBtn.Visible = false;
            };

            carOrderForm.searchBxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                viewOrders();
            };

        }

        
        private void viewAll()
        {
            string sql = $"SELECT car_order_id AS ID, total_units AS TOTAL_UNITS, total_discount AS TOTAL_DISCOUNT, grand_total AS GRAND_TOTAL, order_date_time AS ORDER_DATE FROM CarOrder";
            loadDataInDataGridView(sql, carOrderForm.carOrderTableDgv);
        }

        private void viewOrders()
        {
            string sql = $"SELECT car_order_id AS ID, total_units AS TOTAL_UNITS, total_discount AS TOTAL_DISCOUNT, grand_total AS GRAND_TOTAL, order_date_time AS ORDER_DATE, C.first_name AS FIRST_NAME, C.last_name AS LAST_NAME, OS.order_status AS STATUS, C.customer_id AS CUSTOMER_ID FROM CarOrder CO JOIN Customer C ON CO.customer_id_fk = C.customer_id JOIN OrderStatus OS ON CO.order_status_id_fk = OS.order_status_id WHERE CO.car_order_id LIKE '{carOrderForm.searchBxTxt.Text}%' OR CO.customer_id_fk LIKE '{carOrderForm.searchBxTxt.Text}%' OR C.last_name LIKE '{carOrderForm.searchBxTxt.Text}%' OR C.first_name LIKE '{carOrderForm.searchBxTxt.Text}%' OR OS.order_status LIKE '{carOrderForm.searchBxTxt.Text}%' OR CO.order_date_time LIKE '{carOrderForm.searchBxTxt.Text}%'";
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

                    carOrderId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    units = selectedRow.Cells["TOTAL_UNITS"].Value.ToString();
                    totalDiscount = decimal.Parse(selectedRow.Cells["TOTAL_DISCOUNT"].Value.ToString());
                    grandTotal = decimal.Parse(selectedRow.Cells["GRAND_TOTAL"].Value.ToString());
                    orderDate = DateTime.Parse(selectedRow.Cells["ORDER_DATE"].Value.ToString());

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
                AppClass.formLoadInsidePanel(new CarBillPaymentForm(carOrderForm.loadPanel, carBill), carOrderForm.loadPanel);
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

        private void setUpCancelOrder()
        {
            string status = orderStatus();

            switch (status)
            {
                case "Delivered":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    carOrderForm.deliverBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Teal;
                    break;
                case "Cancelled":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    carOrderForm.deliverBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Red;
                    break;
                case "Shipping":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.deliverBtn.Visible = true;
                    carOrderForm.makePaymentBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.DarkGreen;
                    break;
                case "Payment pending":
                    carOrderForm.cancelOrderBtn.Visible = true;
                    carOrderForm.makePaymentBtn.Visible = true;
                    carOrderForm.deliverBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Orange;
                    break;
                case "Processing":
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    carOrderForm.deliverBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.DarkGoldenrod;
                    break;
                default:
                    carOrderForm.cancelOrderBtn.Visible = false;
                    carOrderForm.makePaymentBtn.Visible = false;
                    carOrderForm.deliverBtn.Visible = false;
                    carOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Black;
                    break;
            }
        }

        private void cancelOrder()
        {
            string cancelOrderSql = $"UPDATE CarOrder SET order_status_id_fk = 4 WHERE car_order_id = {carOrderForm.carOrderIdTxt.Text}";
            execute(cancelOrderSql, executeType.update);
        }
        private void deliverOrder()
        {
            string cancelOrderSql = $"UPDATE CarOrder SET order_status_id_fk = 3 WHERE car_order_id = {carOrderForm.carOrderIdTxt.Text}";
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
