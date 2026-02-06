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
    class ModelColorConfigsClass : DBClass
    {

        public int modelColorId{ get; set; }
        public int quantity {  get; set; }
        public int remaining {  get; set; }
        public int modelIdFk { get; set; }
        public int colorIdFk { get; set; }


        public ModelColorForm modelColorForm {  get; set; }

        public ModelColorConfigsClass(ModelColorForm _colorModelForm)
        {
            modelColorForm = _colorModelForm;
            viewAll();

            string sqlColor = $"SELECT * FROM Color";
            loadFKInComboBox(sqlColor, modelColorForm.colorIdCmb, "color", "color_id");
            string sqlModel = $"SELECT * FROM Model";
            loadFKInComboBox(sqlModel, modelColorForm.modelIdCmb, "model", "model_id");

            modelColorForm.addBtn.Click += (object sender, EventArgs e) => save();
            modelColorForm.updateBtn.Click += (object sender, EventArgs e) => update();
            modelColorForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            modelColorForm.modelColorTableDgv.CellClick += cellClick;

            modelColorForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                modelColorForm.modelColorIdTxt.Clear();
                modelColorForm.quantityTxt.Clear();
                modelColorForm.remainingTxt.Clear();
            };

        }

        private void save()
        {
            string sql = $"INSERT INTO ModelColor VALUES ({modelColorForm.quantityTxt.Text}, {modelColorForm.remainingTxt.Text}, {modelColorForm.colorIdCmb.SelectedValue}, {modelColorForm.modelIdCmb.SelectedValue})";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE ModelColor SET quantity = {modelColorForm.quantityTxt.Text}, remaining = {modelColorForm.remainingTxt.Text}, color_id_fk = {modelColorForm.colorIdCmb.SelectedValue}, model_id_fk = {modelColorForm.modelIdCmb.SelectedValue} WHERE model_color_id = {modelColorForm.modelColorIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM ModelColor WHERE model_color_id = {modelColorForm.modelColorIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM ModelColor";
            loadDataInDataGridView(sql, modelColorForm.modelColorTableDgv);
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

                    modelColorId = int.Parse(selectedRow.Cells["model_color_id"].Value.ToString());
                    quantity = int.Parse(selectedRow.Cells["quantity"].Value.ToString());
                    remaining = int.Parse(selectedRow.Cells["remaining"].Value.ToString());

                    modelColorForm.modelColorIdTxt.Text = modelColorId.ToString();
                    modelColorForm.quantityTxt.Text = quantity.ToString();
                    modelColorForm.remainingTxt.Text = remaining.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
