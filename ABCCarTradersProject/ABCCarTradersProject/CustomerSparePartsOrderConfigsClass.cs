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
    class CustomerSparePartsOrderConfigsClass : DBClass
    {

        public int sparePartsOrderId { get; set; }
        public decimal totalAmount { get; set; }
        public DateTime orderDate { get; set; }
        public decimal overallDiscount { get; set; }
        public float totalUnits { get; set; }
        public decimal grandTotal { get; set; }
        public int customerIdFk { get; set; }
        public int orderStatusIdFk { get; set; }

        sparePartsBill sparePartsBill;

        public CustomerSparePartsOrderForm sparePartsOrderForm { get; set; }

        public CustomerSparePartsOrderConfigsClass(CustomerSparePartsOrderForm _sparePartsOrderForm)
        {
            sparePartsOrderForm = _sparePartsOrderForm;
            viewAll();

            sparePartsOrderForm.sparePartsOrderTableDgv.CellClick += cellClick;

            sparePartsOrderForm.orderDetailsBtn.Click += (object sender, EventArgs e) =>
            {
                sparePartsOrderForm.Hide();
                AppClass.formLoadInsidePanel(new CustomerSparePartsOrderDetailForm(sparePartsOrderForm.loadPanel, sparePartsOrderId, sparePartsOrderForm.customerId), sparePartsOrderForm.loadPanel);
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
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM SparePartsOrder WHERE customer_id_fk = {sparePartsOrderForm.customerId}";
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

                    sparePartsOrderId = int.Parse(selectedRow.Cells["spare_parts_order_id"].Value.ToString());
                    totalUnits = float.Parse(selectedRow.Cells["total_units"].Value.ToString());
                    overallDiscount = decimal.Parse(selectedRow.Cells["total_discount"].Value.ToString());
                    grandTotal = decimal.Parse(selectedRow.Cells["grand_total"].Value.ToString());
                    orderDate = DateTime.Parse(selectedRow.Cells["order_date_time"].Value.ToString());
                    customerIdFk = int.Parse(selectedRow.Cells["customer_id_fk"].Value.ToString());
                    orderStatusIdFk = int.Parse(selectedRow.Cells["order_status_id_fk"].Value.ToString());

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
                AppClass.formLoadInsidePanel(new CustomerSparePartsBillPaymentForm(sparePartsOrderForm.loadPanel, sparePartsBill, sparePartsOrderForm.customerId), sparePartsOrderForm.loadPanel);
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

        // setup cancel button visible 
        private void setUpCancelOrder()
        {
            string status = orderStatus();

            switch (status)
            {
                case "Delivered":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Cancelled":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Shipping":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    break;
                case "Payment pending":
                    sparePartsOrderForm.cancelOrderBtn.Visible = true;
                    sparePartsOrderForm.makePaymentBtn.Visible = true;
                    break;
                case "Processing":
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    break;
                default:
                    sparePartsOrderForm.cancelOrderBtn.Visible = false;
                    sparePartsOrderForm.makePaymentBtn.Visible = false;
                    break;
            }
        }

        private void cancelOrder()
        {
            string cancelOrderSql = $"UPDATE SparePartsOrder SET order_status_id_fk = 4 WHERE spare_parts_order_id = {sparePartsOrderForm.sparePartsOrderIdTxt.Text}";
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
