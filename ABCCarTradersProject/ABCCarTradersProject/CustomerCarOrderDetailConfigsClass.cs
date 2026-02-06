using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class CustomerCarOrderDetailConfigsClass : DBClass
    {
        public int carOrderDetailId { get; set; }
        public double unit { get; set; }
        public double unitDiscount { get; set; }
        public double totalAmount { get; set; }
        public int customerId { get; set; }

        public CustomerCarOrderDetailForm carOrderDetailForm { get; set; }

        public CustomerCarOrderDetailConfigsClass(CustomerCarOrderDetailForm _customerCarOrderDetailForm)
        {

            carOrderDetailForm = _customerCarOrderDetailForm;

            viewAll();

            carOrderDetailForm.carOrderDetailTableDgv.CellClick += cellClick;

            carOrderDetailForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                carOrderDetailForm.carOrderDetailIdTxt.Clear();
                carOrderDetailForm.brandTxt.Clear();
                carOrderDetailForm.modelTxt.Clear();
                carOrderDetailForm.unitTxt.Clear();
                carOrderDetailForm.priceTxt.Clear();
                carOrderDetailForm.unitDiscountTxt.Clear();
                carOrderDetailForm.totalAmountTxt.Clear();
                carOrderDetailForm.customerIdTxt.Clear();
            };

            carOrderDetailForm.backbtn.Click += (object sender, EventArgs e) =>
            {
                carOrderDetailForm.Hide();
                AppClass.formLoadInsidePanel(new CustomerCarOrderForm(carOrderDetailForm.loadPanel, carOrderDetailForm.customerId), carOrderDetailForm.loadPanel);
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT COD.car_order_detail_id AS ID, B.brand AS BRAND, M.model AS MODEL, COD.unit AS UNITS, M.sell_price AS PRICE, M.unit_discount AS UNIT_DISCOUNT, COD.total_amount AS TOTAL_AMOUNT, CO.customer_id_fk AS CUSTOMER_ID FROM CarOrderDetail COD JOIN CarOrder CO ON COD.car_order_id_fk = CO.car_order_id JOIN ModelColor MC ON COD.model_color_id_fk = MC.model_color_id JOIN Model M ON MC.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id WHERE COD.car_order_id_fk = {carOrderDetailForm.carOrderId}";
            loadDataInDataGridView(sql, carOrderDetailForm.carOrderDetailTableDgv);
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

                    carOrderDetailId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    string brand = selectedRow.Cells["BRAND"].Value.ToString();
                    string model = selectedRow.Cells["MODEL"].Value.ToString();
                    unit = double.Parse(selectedRow.Cells["UNITS"].Value.ToString());
                    double price = double.Parse(selectedRow.Cells["PRICE"].Value.ToString());
                    unitDiscount = double.Parse(selectedRow.Cells["UNIT_DISCOUNT"].Value.ToString());
                    totalAmount = double.Parse(selectedRow.Cells["TOTAL_AMOUNT"].Value.ToString());
                    customerId = int.Parse(selectedRow.Cells["CUSTOMER_ID"].Value.ToString());

                    carOrderDetailForm.carOrderDetailIdTxt.Text = carOrderDetailId.ToString();
                    carOrderDetailForm.brandTxt.Text = brand;
                    carOrderDetailForm.modelTxt.Text = model;
                    carOrderDetailForm.unitTxt.Text = unit.ToString();
                    carOrderDetailForm.priceTxt.Text = price.ToString();
                    carOrderDetailForm.unitDiscountTxt.Text = unitDiscount.ToString();
                    carOrderDetailForm.totalAmountTxt.Text = totalAmount.ToString();
                    carOrderDetailForm.customerIdTxt.Text = customerId.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Console.WriteLine(ex);
            }
        }

    }
}
