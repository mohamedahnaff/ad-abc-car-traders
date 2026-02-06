using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class ColorConfigsClass : DBClass
    {

        public int colorId {  get; set; }
        public string color { get; set; }
        public string colorCode { get; set; }

        public ColorForm colorForm { get; set; }


        public ColorConfigsClass(ColorForm _colorForm)
        {
            colorForm = _colorForm;
            viewAll();

            colorForm.addBtn.Click += (object sender, EventArgs e) => save();
            colorForm.updateBtn.Click += (object sender, EventArgs e) => update();
            colorForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            colorForm.colorTableDgv.CellClick += cellClick;

            colorForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                colorForm.colorIdTxt.Clear();
                colorForm.colorTxt.Clear();
                colorForm.colorCodeTxt.Clear();
            };


        }

        private void save()
        {
            string sql = $"INSERT INTO Color VALUES ('{colorForm.colorTxt.Text}', '{colorForm.colorCodeTxt.Text}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE Color SET color = '{colorForm.colorTxt.Text}', color_code = '{colorForm.colorCodeTxt.Text}' WHERE color_id = {colorForm.colorIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM Color WHERE color_id = {colorForm.colorIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM Color";
            loadDataInDataGridView(sql, colorForm.colorTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex > -1)
            {
                DataGridView dgv = (DataGridView)sender;
                DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                colorId = int.Parse(selectedRow.Cells["color_id"].Value.ToString());
                color = selectedRow.Cells["color"].Value.ToString();
                colorCode = selectedRow.Cells["color_code"].Value.ToString();

                colorForm.colorIdTxt.Text = colorId.ToString();
                colorForm.colorTxt.Text = color.ToString();
                colorForm.colorCodeTxt.Text = colorCode.ToString();
            }


        }

    }
}
