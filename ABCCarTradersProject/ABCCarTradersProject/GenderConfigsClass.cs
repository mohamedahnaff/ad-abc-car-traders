using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class GenderConfigsClass : DBClass
    {

        public int genderId { get; set; }
        public string genderType { get; set; }

        public GenderForm genderForm { get; set; }

        public GenderConfigsClass(GenderForm _genderForm)
        {

            genderForm = _genderForm;
            viewAll();

            genderForm.addBtn.Click += (object sender, EventArgs e) => save();
            genderForm.updateBtn.Click += (object sender, EventArgs e) => update();
            genderForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            genderForm.clearBtn.Click += (object sender, EventArgs e) =>
            {
                genderForm.genderIdTxt.Clear();
                genderForm.genderTypeTxt.Clear();
            };

            genderForm.genderTableDgv.CellClick += cellClick;

        }

        private void save()
        {
            string sql = $"INSERT INTO Gender VALUES ('{genderForm.genderTypeTxt.Text}')";
            execute(sql, executeType.save);
            viewAll();
        }

        private void update()
        {
            string sql = $"UPDATE Gender SET gender_type = '{genderForm.genderTypeTxt.Text}' WHERE gender_id = {genderForm.genderIdTxt.Text};";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM Gender WHERE gender_id = {genderForm.genderIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM Gender";
            loadDataInDataGridView(sql, genderForm.genderTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex > -1)
            {

                DataGridView dgv = (DataGridView)sender;
                DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                genderId = int.Parse(selectedRow.Cells["gender_id"].Value.ToString());
                genderType = selectedRow.Cells["gender_type"].Value.ToString();


                genderForm.genderIdTxt.Text = genderId.ToString();
                genderForm.genderTypeTxt.Text = genderType;

            }
        }

    }
}
