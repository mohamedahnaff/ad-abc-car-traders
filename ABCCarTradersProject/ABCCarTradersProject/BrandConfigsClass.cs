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
    class BrandConfigsClass : DBClass
    {

        public int brandId {  get; set; }
        public string brand {  get; set; }

        private BrandForm brandForm {  get; set; }

        public BrandConfigsClass(BrandForm _brandForm)
        {
            brandForm = _brandForm;

            viewAll();

            brandForm.addBtn.Click += (object sender, EventArgs e) => save();
            brandForm.updateBtn.Click += (object sender, EventArgs e) => update();
            brandForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            brandForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                brandForm.brandIdTxt.Clear();
                brandForm.brandNameTxt.Clear();
            };

            brandForm.brandTableDgv.CellClick += cellClick;

        }

        private void save()
        {
            string sql = $"INSERT INTO Brand VALUES ('{brandForm.brandNameTxt.Text}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE Brand SET brand = '{brandForm.brandNameTxt.Text}' WHERE brand_id = {brandForm.brandIdTxt.Text};";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM Brand WHERE brand_id = {brandForm.brandIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM Brand";
            loadDataInDataGridView(sql, brandForm.brandTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex > -1)
            {

                DataGridView dgv = (DataGridView)sender;
                DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                brandId = int.Parse(selectedRow.Cells["brand_id"].Value.ToString());
                brand = selectedRow.Cells["brand"].Value.ToString();


                brandForm.brandIdTxt.Text = brandId.ToString();
                brandForm.brandNameTxt.Text = brand;

            }
        }

    }
}
