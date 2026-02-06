using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ABCCarTradersProject
{

    public struct sparePartsBill
    {
        public int orderId;
        public decimal amount;
    }
    class SparePartsOrderConfigsClass : DBClass
    {

        public int sparePartsOrderId { get; set; }
        public decimal totalAmount { get; set; }
        public DateTime orderDate { get; set; }
        public decimal overallDiscount { get; set; }
        public float totalUnits { get; set; }
        public decimal grandTotal { get; set; }

        public SparePartsOrderForm sparePartsOrderForm { get; set; }

        sparePartsBill sparePartsBill;
        public SparePartsOrderConfigsClass(SparePartsOrderForm _sparePartsOrderForm)
        {
            sparePartsOrderForm = _sparePartsOrderForm;
            viewAll();

            sparePartsOrderForm.sparePartsOrderTableDgv.CellClick += cellClick;

            sparePartsOrderForm.orderDetailsBtn.Click += (object sender, EventArgs e) =>
            {
                sparePartsOrderForm.Hide();
                AppClass.formLoadInsidePanel(new SparePartsOrderDetailForm(sparePartsOrderId, sparePartsOrderForm.loadPanel), sparePartsOrderForm.loadPanel);
            };

            sparePartsOrderForm.makePaymentBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
            };
            sparePartsOrderForm.cancelOrderBtn.Click += (object sender, EventArgs e) =>
            {
                cancelOrder();
                sparePartsOrderForm.cancelOrderBtn.Visible = false;
            };
            sparePartsOrderForm.deliverBtn.Click += (object sender, EventArgs e) =>
            {
                deliverOrder();
                sparePartsOrderForm.deliverBtn.Visible = false;
            };

            sparePartsOrderForm.searchBxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                viewOrders();
            };
        }

        private void viewAll()
        {
            string sql = $"SELECT spare_parts_order_id AS ID, total_units AS TOTAL_UNITS, total_discount AS TOTAL_DISCOUNT, grand_total AS GRAND_TOTAL, order_date_time AS ORDER_DATE FROM SparePartsOrder";
            loadDataInDataGridView(sql, sparePartsOrderForm.sparePartsOrderTableDgv);
        }

        private void viewOrders()
        {
            string sql = $"SELECT spare_parts_order_id AS ID, SPO.total_units AS TOTAL_UNITS, SPO.total_discount AS TOTAL_DISCOUNT, SPO.grand_total AS GRAND_TOTAL, SPO.order_date_time AS ORDER_DATE, C.first_name AS FIRST_NAME, C.last_name AS LAST_NAME, OS.order_status AS STATUS, C.customer_id AS CUSTOMER_ID FROM SparePartsOrder SPO JOIN Customer C ON SPO.customer_id_fk = C.customer_id JOIN OrderStatus OS ON SPO.order_status_id_fk = OS.order_status_id WHERE SPO.spare_parts_order_id LIKE '{sparePartsOrderForm.searchBxTxt.Text}%' OR SPO.customer_id_fk LIKE '{sparePartsOrderForm.searchBxTxt.Text}%' OR C.last_name LIKE '{sparePartsOrderForm.searchBxTxt.Text}%' OR C.first_name LIKE '{sparePartsOrderForm.searchBxTxt.Text}%' OR OS.order_status LIKE '{sparePartsOrderForm.searchBxTxt.Text}%' OR SPO.order_date_time LIKE '{sparePartsOrderForm.searchBxTxt.Text}%'";
            loadDataInDataGridView(sql, sparePartsOrderForm.sparePartsOrderTableDgv);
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

                    sparePartsOrderId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    totalUnits = float.Parse(selectedRow.Cells["TOTAL_UNITS"].Value.ToString());
                    overallDiscount = decimal.Parse(selectedRow.Cells["TOTAL_DISCOUNT"].Value.ToString());
                    grandTotal = decimal.Parse(selectedRow.Cells["GRAND_TOTAL"].Value.ToString());
                    orderDate = DateTime.Parse(selectedRow.Cells["ORDER_DATE"].Value.ToString());

                    sparePartsOrderForm.sparePartsOrderIdTxt.Text = sparePartsOrderId.ToString();
                    sparePartsOrderForm.totalUnitsTxt.Text = totalAmount.ToString();
                    sparePartsOrderForm.totalDiscountTxt.Text = overallDiscount.ToString();
                    sparePartsOrderForm.orderDateDatePicker.Text = orderDate.ToString();
                    sparePartsOrderForm.grandTotalTxt.Text = grandTotal.ToString();

                    viewSparePartsOrder();
                    orderStatus();
                    setUpCancelOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void viewSparePartsOrder()
        {
            if (string.IsNullOrEmpty(sparePartsOrderForm.sparePartsOrderIdTxt.Text))
            {
                sparePartsOrderForm.orderDetailsBtn.Visible = false;
                sparePartsOrderForm.makePaymentBtn.Visible = false;
                sparePartsOrderForm.cancelOrderBtn.Visible = false;
            }
            else
            {
                sparePartsOrderForm.orderDetailsBtn.Visible = true;
                sparePartsOrderForm.makePaymentBtn.Visible = true;
            }
        }

        private void makePayment()
        {
            string sql = $"SELECT * FROM SparePartsBillPayment WHERE spare_parts_order_id_fk = {sparePartsOrderForm.sparePartsOrderIdTxt.Text}";
            DataTable dt = getDataFromDB(sql);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("You already paid!");
            }
            else
            {
                sparePartsBill.orderId = sparePartsOrderId;
                sparePartsBill.amount = grandTotal;
                AppClass.formLoadInsidePanel(new SparePartsBillPaymentForm(sparePartsOrderForm.loadPanel, sparePartsBill), sparePartsOrderForm.loadPanel);
            }
        }

        private string orderStatus()
        {
            string sql = $"SELECT order_status FROM SparePartsOrder SPO JOIN OrderStatus OS ON SPO.order_status_id_fk = OS.order_status_id WHERE SPO.spare_parts_order_id = {sparePartsOrderId}";
            DataTable dt = getDataFromDB(sql);

            string orderStatus = dt.Rows[0]["order_status"].ToString();
            sparePartsOrderForm.orderStatusLbl.Text = orderStatus;
            return orderStatus;
        }

        private void setUpCancelOrder()
        {
            string status = orderStatus();

            switch (status)
            {
                case "Delivered":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    sparePartsOrderForm.deliverBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Teal;
                    break;
                case "Cancelled":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    sparePartsOrderForm.deliverBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Red;
                    break;
                case "Shipping":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.deliverBtn.Visible = true;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.DarkGreen;
                    break;
                case "Payment pending":
                    sparePartsOrderForm.cancelOrderBtn.Visible = true;
                    sparePartsOrderForm.makePaymentBtn.Visible = true;
                    sparePartsOrderForm.deliverBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Orange;
                    break;
                case "Processing":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    sparePartsOrderForm.deliverBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.DarkGoldenrod;
                    break;
                default:
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    sparePartsOrderForm.deliverBtn.Visible = false;
                    sparePartsOrderForm.orderStatusLbl.ForeColor = System.Drawing.Color.Black;
                    break;
            }
        }

        private void cancelOrder()
        {
            string cancelOrderSql = $"UPDATE SparePartsOrder SET order_status_id_fk = 4 WHERE spare_parts_order_id = {sparePartsOrderForm.sparePartsOrderIdTxt.Text}";
            execute(cancelOrderSql, executeType.update);
        }

        private void deliverOrder()
        {
            string cancelOrderSql = $"UPDATE SparePartsOrder SET order_status_id_fk = 3 WHERE spare_parts_order_id = {sparePartsOrderForm.sparePartsOrderIdTxt.Text}";
            execute(cancelOrderSql, executeType.update);
        }

        private void clearAll()
        {
            sparePartsOrderForm.sparePartsOrderIdTxt.Clear();
            sparePartsOrderForm.totalUnitsTxt.Clear();
            sparePartsOrderForm.totalDiscountTxt.Clear();
            sparePartsOrderForm.grandTotalTxt.Clear();
            sparePartsOrderForm.orderStatusLbl.Text = "progress...";

            viewSparePartsOrder();
        }

    }
}
