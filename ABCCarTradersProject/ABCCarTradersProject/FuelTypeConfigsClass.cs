using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class FuelTypeConfigsClass : DBClass
    {

        public int fuelTypeId {  get; set; }
        public string fuelType { get; set; }

        public FuelTypeForm fuelTypeForm { get; set; }

        public FuelTypeConfigsClass(FuelTypeForm _fuelTypeForm)
        {
            fuelTypeForm = _fuelTypeForm;
            viewAll();

            fuelTypeForm.addBtn.Click += (object sender, EventArgs e) => save();
            fuelTypeForm.updateBtn.Click += (object sender, EventArgs e) => update();
            fuelTypeForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            fuelTypeForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                fuelTypeForm.fuelTypeIdTxt.Clear();
                fuelTypeForm.fuelTypeTxt.Clear();
            };

            fuelTypeForm.fuelTypeTableDgv.CellClick += cellClick;
        }

        private void save()
        {
            string sql = $"INSERT INTO FuelType VALUES ('{fuelTypeForm.fuelTypeTxt.Text}'";
            execute(sql, executeType.save);
            viewAll();
        }
        private void update()
        {
            string sql = $"UPDATE FuelType SET fuel_type = '{fuelTypeForm.fuelTypeIdTxt.Text}' WHERE fuel_type_id = {fuelTypeForm.fuelTypeIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }
        private void delete()
        {
            string sql = $"DELETE FROM FuelType WHERE fuel_type_id = {fuelTypeForm.fuelTypeIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM FuelType";
            loadDataInDataGridView(sql, fuelTypeForm.fuelTypeTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex > -1)
            {

                DataGridView dgv = (DataGridView)sender;
                DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                fuelTypeId = int.Parse(selectedRow.Cells["fuel_type_id"].Value.ToString());
                fuelType = selectedRow.Cells["fuel_type"].Value.ToString();


                fuelTypeForm.fuelTypeIdTxt.Text = fuelTypeId.ToString();
                fuelTypeForm.fuelTypeTxt.Text = fuelType;
            }
        }
    }
}
