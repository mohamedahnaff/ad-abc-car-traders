using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCCarTradersProject
{
    class CustomerCarBillPaymentConfigsClass : DBClass
    {

        public CustomerCarBillPaymentForm customerCarBillPaymentForm { get;set;}

        public CustomerCarBillPaymentConfigsClass(CustomerCarBillPaymentForm _customerCarBillPaymentForm)
        {

            customerCarBillPaymentForm = _customerCarBillPaymentForm;

            customerCarBillPaymentForm.amountTxt.Text = customerCarBillPaymentForm.carBill.amount.ToString();
            customerCarBillPaymentForm.carOrderIdTxt.Text = customerCarBillPaymentForm.carBill.orderId.ToString();

            viewAll();

            string sqlPaymentType = $"SELECT * FROM PaymentType";
            loadFKInComboBox(sqlPaymentType, customerCarBillPaymentForm.paymentTypeIdCmb, "payment_type", "payment_type_id");

            customerCarBillPaymentForm.payBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
                customerCarBillPaymentForm.payBtn.Visible = false;
            };
            customerCarBillPaymentForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                AppClass.formLoadInsidePanel(new CustomerCarOrderForm(customerCarBillPaymentForm.loadPanel, customerCarBillPaymentForm.customerId), customerCarBillPaymentForm.loadPanel);
            };

        }


        private void viewAll()
        {
            string sql = $"SELECT * FROM CarBillPayment";
            loadDataInDataGridView(sql, customerCarBillPaymentForm.carBillPaymentTableDgv);
        }

        private void makePayment()
        {
            string sql = $"INSERT INTO CarBillPayment VALUES ('{customerCarBillPaymentForm.amountTxt.Text}', '{DateTime.Today}', {customerCarBillPaymentForm.carOrderIdTxt.Text}, {customerCarBillPaymentForm.paymentTypeIdCmb.SelectedValue})";
            execute(sql, executeType.save);

            string sqlUpdate = $"UPDATE CarOrder SET order_status_id_fk = 2 WHERE car_order_id = {customerCarBillPaymentForm.carOrderIdTxt.Text}";
            execute(sqlUpdate, executeType.update);
        }

    }
}
