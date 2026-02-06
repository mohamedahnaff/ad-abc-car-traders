using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class SparePartsBillPaymentConfigsClass : DBClass
    {

        public SparePartsBillPaymentForm sparePartsBillPaymentForm { get; set; }

        public SparePartsBillPaymentConfigsClass(SparePartsBillPaymentForm _sparePartsBillPaymentForm)
        {
            sparePartsBillPaymentForm = _sparePartsBillPaymentForm;

            sparePartsBillPaymentForm.amountTxt.Text = sparePartsBillPaymentForm.sparePartsBill.amount.ToString();
            sparePartsBillPaymentForm.sparePartsOrderIdTxt.Text = sparePartsBillPaymentForm.sparePartsBill.orderId.ToString();
            viewAll();

            string sqlPaymentType = $"SELECT * FROM PaymentType";
            loadFKInComboBox(sqlPaymentType, sparePartsBillPaymentForm.paymentTypeIdCmb, "payment_type", "payment_type_id");

            sparePartsBillPaymentForm.payBtn.Click += (object sender, EventArgs e) =>
            {
                makePayment();
                sparePartsBillPaymentForm.payBtn.Visible = false;
            };
            sparePartsBillPaymentForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                AppClass.formLoadInsidePanel(new SparePartsOrderForm(sparePartsBillPaymentForm.loadPanel), sparePartsBillPaymentForm.loadPanel);
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM SparePartsBillPayment";
            loadDataInDataGridView(sql, sparePartsBillPaymentForm.sparePartsBillPaymentTableDgv);
        }

        private void makePayment()
        {
            string sql = $"INSERT INTO SparePartsBillPayment VALUES ('{sparePartsBillPaymentForm.amountTxt.Text}', '{DateTime.Today}', {sparePartsBillPaymentForm.sparePartsOrderIdTxt.Text}, {sparePartsBillPaymentForm.paymentTypeIdCmb.SelectedValue})";
            execute(sql, executeType.save);

            string sqlUpdate = $"UPDATE SparePartsOrder SET order_status_id_fk = 2 WHERE spare_parts_order_id = {sparePartsBillPaymentForm.sparePartsOrderIdTxt.Text}";
            execute(sqlUpdate, executeType.update);
        }

    }
}
