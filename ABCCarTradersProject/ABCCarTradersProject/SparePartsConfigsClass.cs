using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class SparePartsConfigsClass : DBClass
    {
        public int sparePartsId { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public DateTime regDate { get; set; }
        public string warrantyDuration { get; set; }
        public float quantity { get; set; }
        public float remaining { get; set; }
        public decimal unitDiscount { get; set; }
        public decimal unitPrice { get; set; }
        public decimal sellPrice { get; set; }
        public string description { get; set; }
        public int modelIdFk { get; set; }
        public string imagePath { get; set; }

        public SparePartsForm sparePartsForm { get; set; }

        public SparePartsConfigsClass(SparePartsForm _sparePartsForm)
        {
            try
            {
                sparePartsForm = _sparePartsForm;
                viewAll();

                string sqlBrand = $"SELECT * FROM Model";
                loadFKInComboBox(sqlBrand, sparePartsForm.modelIdCmb, "model", "model_id");

                sparePartsForm.addBtn.Click += (object sender, EventArgs e) => save();
                sparePartsForm.updateBtn.Click += (object sender, EventArgs e) => update();
                sparePartsForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
                sparePartsForm.sparePartsTableDgv.CellClick += cellClick;

                sparePartsForm.clearBtn.Click += (object sender, EventArgs e) => clearFields();

                sparePartsForm.uploadImageBtn.Click += (object sender, EventArgs e) =>
                {
                    imagePath = uploadImage("SparePartsImages");
                    if (imagePath != null)
                    {
                        sparePartsForm.sparePartsImagePicBx.Image = new Bitmap(imagePath);
                    }
                    else
                    {
                        MessageBox.Show("Image not selected.");
                    }
                };

                sparePartsForm.searchBxTxt.TextChanged += (object sender, EventArgs e) =>
                {
                    searchSpareParts();
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void save()
        {
            string sql = $"INSERT INTO SpareParts VALUES ('{sparePartsForm.nameTxt.Text}', '{sparePartsForm.codeTxt.Text}', '{sparePartsForm.regDateDatePicker.Text}', '{sparePartsForm.warrantyDurationTxt.Text}', {sparePartsForm.quantityTxt.Text}, {sparePartsForm.remainingTxt.Text}, {sparePartsForm.unitDiscountTxt.Text}, {sparePartsForm.unitPriceTxt.Text}, {sparePartsForm.sellPriceTxt.Text}, '{sparePartsForm.descriptionRicTxt.Text}', {sparePartsForm.modelIdCmb.SelectedValue}, '{imagePath}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE SpareParts SET name = '{sparePartsForm.nameTxt.Text}', code = '{sparePartsForm.codeTxt.Text}', reg_date = '{sparePartsForm.regDateDatePicker.Text}', warranty_duration = '{sparePartsForm.warrantyDurationTxt.Text}', quantity = {sparePartsForm.quantityTxt.Text}, remaining = {sparePartsForm.remainingTxt.Text}, unit_discount = {sparePartsForm.unitDiscountTxt.Text}, unit_price = {sparePartsForm.unitPriceTxt.Text}, sell_price = {sparePartsForm.sellPriceTxt.Text}, description = '{sparePartsForm.descriptionRicTxt.Text}', model_id_fk = {sparePartsForm.modelIdCmb.SelectedValue}, image_path = '{imagePath}' WHERE spare_parts_id = {sparePartsForm.sparePartsIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM SpareParts WHERE spare_parts_id = {sparePartsForm.sparePartsIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM SpareParts";
            loadDataInDataGridView(sql, sparePartsForm.sparePartsTableDgv);
        }
        private void searchSpareParts()
        {
            string sql = $"SELECT * FROM SpareParts WHERE name LIKE '{sparePartsForm.searchBxTxt.Text}%' OR spare_parts_id LIKE '{sparePartsForm.searchBxTxt.Text}%'";
            loadDataInDataGridView(sql, sparePartsForm.sparePartsTableDgv);
        }
        private void clearFields()
        {
            sparePartsForm.sparePartsIdTxt.Clear();
            sparePartsForm.nameTxt.Clear();
            sparePartsForm.codeTxt.Clear();
            sparePartsForm.warrantyDurationTxt.Clear();
            sparePartsForm.quantityTxt.Clear();
            sparePartsForm.remainingTxt.Clear();
            sparePartsForm.unitDiscountTxt.Clear();
            sparePartsForm.unitPriceTxt.Clear();
            sparePartsForm.sellPriceTxt.Clear();
            sparePartsForm.descriptionRicTxt.Clear();

            sparePartsForm.sparePartsImagePicBx.Image = null;
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            try
            {
                if (rowIndex > -1)
                {

                    clearFields();

                    DataGridView dgv = (DataGridView)sender;
                    DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                    sparePartsId = int.Parse(selectedRow.Cells["spare_parts_id"].Value.ToString());
                    name = selectedRow.Cells["name"].Value.ToString();
                    code = selectedRow.Cells["code"].Value.ToString();
                    regDate = DateTime.Parse(selectedRow.Cells["reg_date"].Value.ToString());
                    warrantyDuration = selectedRow.Cells["warranty_duration"].Value.ToString();
                    quantity = float.Parse(selectedRow.Cells["quantity"].Value.ToString());
                    remaining = float.Parse(selectedRow.Cells["remaining"].Value.ToString());
                    unitDiscount = decimal.Parse(selectedRow.Cells["unit_discount"].Value.ToString());
                    unitPrice = decimal.Parse(selectedRow.Cells["unit_price"].Value.ToString());
                    sellPrice = decimal.Parse(selectedRow.Cells["sell_price"].Value.ToString());
                    description = selectedRow.Cells["description"].Value.ToString();
                    modelIdFk = int.Parse(selectedRow.Cells["model_id_fk"].Value.ToString());
                    imagePath = selectedRow.Cells["image_path"].Value.ToString();

                    sparePartsForm.sparePartsIdTxt.Text = sparePartsId.ToString();
                    sparePartsForm.nameTxt.Text = name.ToString();
                    sparePartsForm.codeTxt.Text = code.ToString();
                    sparePartsForm.regDateDatePicker.Text = regDate.ToString();
                    sparePartsForm.warrantyDurationTxt.Text = warrantyDuration.ToString();
                    sparePartsForm.quantityTxt.Text = quantity.ToString();
                    sparePartsForm.remainingTxt.Text = remaining.ToString();
                    sparePartsForm.unitDiscountTxt.Text = unitDiscount.ToString();
                    sparePartsForm.unitPriceTxt.Text = unitPrice.ToString();
                    sparePartsForm.sellPriceTxt.Text = sellPrice.ToString();
                    sparePartsForm.descriptionRicTxt.Text = description.ToString();

                    if (imagePath == null)
                    {
                        MessageBox.Show("The model has no images.");
                    }
                    else
                    {
                        sparePartsForm.sparePartsImagePicBx.Image = new Bitmap(imagePath);
                    }
                }
                else
                {
                    MessageBox.Show("There is no data.");
                }
            }
            catch (ArgumentException argEx)
            {
                MessageBox.Show("The model has no images.");
                Console.WriteLine(argEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("There is no data.");
                Console.WriteLine(ex.Message);
            }
        }

    }
}
