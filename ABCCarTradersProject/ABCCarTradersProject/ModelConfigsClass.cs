using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class ModelConfigsClass : DBClass
    {

        public int modelId {  get; set; }
        public string model { get; set; }
        public int year { get; set; }
        public DateTime regDate { get; set; }
        public decimal unitPrice { get; set; }
        public decimal unitDiscount { get; set; }
        public decimal sellPrice { get; set; }
        public string description { get; set; }
        public string imagePath { get; set; }

        public ModelForm modelForm {  get; set; }

        public ModelConfigsClass(ModelForm _modelForm)
        {
            modelForm = _modelForm;
            viewAll();

            string sqlBrand = $"SELECT * FROM Brand";
            loadFKInComboBox(sqlBrand, modelForm.brandCmb, "brand", "brand_id");
            string sqlFuelType = $"SELECT * FROM FuelType";
            loadFKInComboBox(sqlFuelType, modelForm.fuelTypeCmb, "fuel_type", "fuel_type_id");

            modelForm.addBtn.Click += (object sender, EventArgs e) => save();
            modelForm.updateBtn.Click += (object sender, EventArgs e) => update();
            modelForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            modelForm.modelTableDgv.CellClick += cellClick;

            modelForm.clearBtn.Click += (object sender, EventArgs e) => clearFields();

            modelForm.uploadImageBtn.Click += (object sender, EventArgs e) =>
            {
                try
                {
                    imagePath = uploadImage("CarImages");
                    modelForm.carImagePicBx.Image = new Bitmap(imagePath);
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            };

            modelForm.searchBxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                searchModel();
            };

        }

        private void save()
        {
            string sql = $"INSERT INTO Model VALUES ('{modelForm.modelTxt.Text}', {modelForm.yearTxt.Text}, '{modelForm.regDateDatePicker.Text}', {modelForm.unitPriceTxt.Text}, {modelForm.unitDiscountTxt.Text}, {modelForm.sellPriceTxt.Text}, '{modelForm.descriptionRicTxt.Text}', {modelForm.brandCmb.SelectedValue}, {modelForm.fuelTypeCmb.SelectedValue}, '{imagePath}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE Model SET model = '{modelForm.modelTxt.Text}', year = {modelForm.yearTxt.Text}, reg_date = '{modelForm.regDateDatePicker.Text}', unit_price = {modelForm.unitPriceTxt.Text}, unit_discount = {modelForm.unitDiscountTxt.Text}, sell_price = {modelForm.sellPriceTxt.Text}, description = '{modelForm.descriptionRicTxt.Text}', brand_id_fk = {modelForm.brandCmb.SelectedValue}, fuel_type_id_fk = {modelForm.fuelTypeCmb.SelectedValue}, image_path = '{imagePath}' WHERE model_id = {modelForm.modelIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM Model WHERE model_id = {modelForm.modelIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM Model";
            loadDataInDataGridView(sql, modelForm.modelTableDgv);
        }
        private void searchModel()
        {
            string sql = $"SELECT * FROM Model WHERE model LIKE '{modelForm.searchBxTxt.Text}%' OR model_id LIKE '{modelForm.searchBxTxt.Text}%'";
            loadDataInDataGridView(sql, modelForm.modelTableDgv);
        }

        private void clearFields()
        {
            modelForm.modelIdTxt.Clear();
            modelForm.modelTxt.Clear();
            modelForm.yearTxt.Clear();
            modelForm.unitPriceTxt.Clear();
            modelForm.sellPriceTxt.Clear();
            modelForm.descriptionRicTxt.Clear();

            modelForm.carImagePicBx.Image = null;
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

                    modelId = int.Parse(selectedRow.Cells["model_id"].Value.ToString());
                    model = selectedRow.Cells["model"].Value.ToString();
                    year = int.Parse(selectedRow.Cells["year"].Value.ToString());
                    regDate = DateTime.Parse(selectedRow.Cells["reg_date"].Value.ToString());
                    unitPrice = decimal.Parse(selectedRow.Cells["unit_price"].Value.ToString());
                    unitDiscount = decimal.Parse(selectedRow.Cells["unit_discount"].Value.ToString());
                    sellPrice = decimal.Parse(selectedRow.Cells["sell_price"].Value.ToString());
                    description = selectedRow.Cells["description"].Value.ToString();
                    imagePath = selectedRow.Cells["image_path"].Value.ToString();

                    modelForm.modelIdTxt.Text = modelId.ToString();
                    modelForm.modelTxt.Text = model.ToString();
                    modelForm.yearTxt.Text = year.ToString();
                    modelForm.regDateDatePicker.Text = regDate.ToString();
                    modelForm.unitPriceTxt.Text = unitPrice.ToString();
                    modelForm.unitDiscountTxt.Text = unitDiscount.ToString();
                    modelForm.sellPriceTxt.Text = sellPrice.ToString();
                    modelForm.descriptionRicTxt.Text = description.ToString();

                    if(imagePath == null)
                    {
                        MessageBox.Show("The model has no images.");
                    }
                    else
                    {
                        modelForm.carImagePicBx.Image = new Bitmap(imagePath);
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
                MessageBox.Show("TheThere is no data.");
                Console.WriteLine(ex.Message);
            }
        }

    }
}
