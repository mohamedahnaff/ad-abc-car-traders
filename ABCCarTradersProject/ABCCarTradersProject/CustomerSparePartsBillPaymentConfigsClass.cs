using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCCarTradersProject
{
    class CustomerSparePartsBillPaymentConfigsClass : DBClass
    {

        public CustomerSparePartsBillPaymentForm customerSparePartsBillPaymentForm { get; set; }

        public CustomerSparePartsBillPaymentConfigsClass(CustomerSparePartsBillPaymentForm _customerSparePartsBillPaymentForm)
        {

            customerSparePartsBillPaymentForm = _customerSparePartsBillPaymentForm;

            customerSparePartsBillPaymentForm.amountTxt.Text = customerSparePartsBillPaymentForm.sparePartsBill.amount.ToString();
            customerSparePartsBillPaymentForm.sparePartsOrderIdTxt.Text = customerSparePartsBillPaymentForm.sparePartsBill.orderId.ToString();
            viewAll();

            string sqlPaymentType = $"SELECT * FROM PaymentType";
            loadFKInComboBox(sqlPaymentType, customerSparePartsBillPaymentForm.paymentTypeIdCmb, "payment_type", "payment_type_id");

            customerSparePartsBillPaymentForm.payBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
                customerSparePartsBillPaymentForm.payBtn.Visible = false;
            };
            customerSparePartsBillPaymentForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                AppClass.formLoadInsidePanel(new CustomerSparePartsOrderForm(customerSparePartsBillPaymentForm.loadPanel, customerSparePartsBillPaymentForm.customerId), customerSparePartsBillPaymentForm.loadPanel);
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM SparePartsBillPayment";
            loadDataInDataGridView(sql, customerSparePartsBillPaymentForm.sparePartsBillPaymentTableDgv);
        }

        private void makePayment()
        {
            string sql = $"INSERT INTO SparePartsBillPayment VALUES ('{customerSparePartsBillPaymentForm.amountTxt.Text}', '{DateTime.Today}', {customerSparePartsBillPaymentForm.sparePartsOrderIdTxt.Text}, {customerSparePartsBillPaymentForm.paymentTypeIdCmb.SelectedValue})";
            execute(sql, executeType.save);

            string sqlUpdate = $"UPDATE SparePartsOrder SET order_status_id_fk = 2 WHERE spare_parts_order_id = {customerSparePartsBillPaymentForm.sparePartsOrderIdTxt.Text}";
            execute(sqlUpdate, executeType.update);
        }

    }
}
