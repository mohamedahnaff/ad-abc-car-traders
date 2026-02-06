using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{

    class CustomerSparePartsOrderDetailConfigsClass : DBClass
    {
        public int sparePartsOrderDetailId { get; set; }
        public float unit { get; set; }
        public double unitDiscount { get; set; }
        public double totalAmount { get; set; }
        public int sparePartsIdFk { get; set; }
        public int customerId { get; set; }

        public CustomerSparePartsOrderDetailForm sparePartsOrderDetailForm { get; set; }

        public CustomerSparePartsOrderDetailConfigsClass(CustomerSparePartsOrderDetailForm _customerSparePartsOrderDetailForm)
        {

            sparePartsOrderDetailForm = _customerSparePartsOrderDetailForm;
            viewAll();

            sparePartsOrderDetailForm.sparePartsOrderDetailTableDgv.CellClick += cellClick;

            sparePartsOrderDetailForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                sparePartsOrderDetailForm.sparePartsOrderDetailIdTxt.Clear();
                sparePartsOrderDetailForm.brandTxt.Clear();
                sparePartsOrderDetailForm.modelTxt.Clear();
                sparePartsOrderDetailForm.sparePartNameTxt.Clear();
                sparePartsOrderDetailForm.unitTxt.Clear();
                sparePartsOrderDetailForm.priceTxt.Clear();
                sparePartsOrderDetailForm.unitDiscountTxt.Clear();
                sparePartsOrderDetailForm.totalAmountTxt.Clear();
                sparePartsOrderDetailForm.customerIdTxt.Clear();
            };

            sparePartsOrderDetailForm.backbtn.Click += (object sender, EventArgs e) =>
            {
                sparePartsOrderDetailForm.Hide();
                AppClass.formLoadInsidePanel(new CustomerSparePartsOrderForm(sparePartsOrderDetailForm.loadPanel, sparePartsOrderDetailForm.customerId), sparePartsOrderDetailForm.loadPanel);
            };

        }

        private void viewAll()
        {
            string sql = $"SELECT SPOD.spare_parts_order_detail_id AS ID, B.brand AS BRAND, M.model AS MODEL, SP.name AS SPARE_PART, SPOD.unit AS UNITS, SP.sell_price AS PRICE, SP.unit_discount AS UNIT_DISCOUNT, SPOD.total_amount AS TOTAL_AMOUNT, SPO.customer_id_fk AS CUSTOMER_ID FROM SparePartsOrderDetail SPOD JOIN SparePartsOrder SPO ON SPOD.spare_parts_order_id_fk = SPO.spare_parts_order_id JOIN SpareParts SP ON SPOD.spare_parts_id_fk = SP.spare_parts_id JOIN Model M ON SP.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id WHERE SPOD.spare_parts_order_id_fk = {sparePartsOrderDetailForm.sparePartsOrderId}";
            loadDataInDataGridView(sql, sparePartsOrderDetailForm.sparePartsOrderDetailTableDgv);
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

                    sparePartsOrderDetailId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    string brand = selectedRow.Cells["BRAND"].Value.ToString();
                    string model = selectedRow.Cells["MODEL"].Value.ToString();
                    string sparePart = selectedRow.Cells["SPARE_PART"].Value.ToString();
                    unit = float.Parse(selectedRow.Cells["UNITS"].Value.ToString());
                    double price = double.Parse(selectedRow.Cells["PRICE"].Value.ToString());
                    unitDiscount = double.Parse(selectedRow.Cells["UNIT_DISCOUNT"].Value.ToString());
                    totalAmount = double.Parse(selectedRow.Cells["TOTAL_AMOUNT"].Value.ToString());
                    customerId = int.Parse(selectedRow.Cells["CUSTOMER_ID"].Value.ToString());

                    sparePartsOrderDetailForm.sparePartsOrderDetailIdTxt.Text = sparePartsOrderDetailId.ToString();
                    sparePartsOrderDetailForm.brandTxt.Text = brand;
                    sparePartsOrderDetailForm.modelTxt.Text = model;
                    sparePartsOrderDetailForm.sparePartNameTxt.Text = sparePart;
                    sparePartsOrderDetailForm.unitTxt.Text = unit.ToString();
                    sparePartsOrderDetailForm.priceTxt.Text = price.ToString();
                    sparePartsOrderDetailForm.unitDiscountTxt.Text = unitDiscount.ToString();
                    sparePartsOrderDetailForm.totalAmountTxt.Text = totalAmount.ToString();
                    sparePartsOrderDetailForm.customerIdTxt.Text = customerId.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
