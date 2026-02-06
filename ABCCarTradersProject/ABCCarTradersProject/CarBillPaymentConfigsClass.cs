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
    class CarBillPaymentConfigsClass : DBClass
    {

        public CarBillPaymentForm carBillPaymentForm { get; set; }

        public CarBillPaymentConfigsClass(CarBillPaymentForm _carBillPaymentForm)
        {
            carBillPaymentForm = _carBillPaymentForm;

            carBillPaymentForm.amountTxt.Text = carBillPaymentForm.carBill.amount.ToString();
            carBillPaymentForm.carOrderIdTxt.Text = carBillPaymentForm.carBill.orderId.ToString();

            viewAll();

            string sqlPaymentType = $"SELECT * FROM PaymentType";
            loadFKInComboBox(sqlPaymentType, carBillPaymentForm.paymentTypeIdCmb, "payment_type", "payment_type_id");

            carBillPaymentForm.payBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
                carBillPaymentForm.payBtn.Visible = false;
            };
            carBillPaymentForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                AppClass.formLoadInsidePanel(new CarOrderForm(carBillPaymentForm.loadPanel), carBillPaymentForm.loadPanel);
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM CarBillPayment";
            loadDataInDataGridView(sql, carBillPaymentForm.carBillPaymentTableDgv);
        }

        private void makePayment()
        {
            string sql = $"INSERT INTO CarBillPayment VALUES ('{carBillPaymentForm.amountTxt.Text}', '{DateTime.Today}', {carBillPaymentForm.carOrderIdTxt.Text}, {carBillPaymentForm.paymentTypeIdCmb.SelectedValue})";
            execute(sql, executeType.save);

            string sqlUpdate = $"UPDATE CarOrder SET order_status_id_fk = 2 WHERE car_order_id = {carBillPaymentForm.carOrderIdTxt.Text}";
            execute(sqlUpdate, executeType.update); 
        }

    }
}
