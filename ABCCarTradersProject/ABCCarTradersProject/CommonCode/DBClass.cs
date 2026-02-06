using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject.CommonCode
{

    internal enum executeType
    {
        save, update, delete
    }

    internal class DBClass
    {

        // database connection
        private SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-LTPS91B\SQLEXPRESS;Initial Catalog=ABC_Car_Traders_DB;Integrated Security=True;Encrypt=False");

        // enum execution method
        protected bool execute(string sql, executeType type)
        {
            bool funcStatus = false;

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                int affectedRow = cmd.ExecuteNonQuery();
                if (affectedRow > 0)
                {
                    string msg = type == executeType.save ? "Data saved successfully..." : type == executeType.update ? "Data updated successfully..." : "Data deleted successfully...";
                    MessageBox.Show(msg);

                    funcStatus = true;
                }
                else
                {
                    MessageBox.Show("Contact with your IT department.");
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine(sqlEx.Number);
                Console.WriteLine(sqlEx.Message);
                switch(sqlEx.Number)
                {
                    case 2627:
                        MessageBox.Show("This username is already taken, try another one.");
                        break;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return funcStatus;
        }

        // get data from database method
        protected DataTable getDataFromDB(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return dt;
        }

        // load data in data grid view method
        protected void loadDataInDataGridView(string sql, DataGridView loadTable)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            da.Fill(dt); 
            loadTable.DataSource = dt;
        }

        // load foriegn key in combo box
        protected void loadFKInComboBox(string sql, ComboBox fkBox, string displayName, string valueColumnName)
        {
            DataTable dt = getDataFromDB(sql);
            fkBox.DataSource = dt;
            fkBox.DisplayMember = displayName;
            fkBox.ValueMember = valueColumnName;
        }

        // show update confirmation message method        
        protected bool showUpdateConfirmationMessage()
        {
            return MessageBox.Show("Do you want to update?", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        // show delete confirmation message method        
        protected bool showDeleteConfirmationMessage()
        {
            return MessageBox.Show("Do you want to delete?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Upload Images 
        protected string uploadImage(string profilesFolder)
        {
            string projectLocation = AppDomain.CurrentDomain.BaseDirectory;
            string destFilePath = null;

            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files | *.jpg; *.png; *jpeg";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = openFileDialog.FileName;
                    // customerForm.profileImagePicBx.Image = new Bitmap(path);
                    // projectLocation = AppDomain.CurrentDomain.BaseDirectory;

                    string uploadImagePath = Path.Combine(projectLocation, profilesFolder);

                    if (!Directory.Exists(uploadImagePath))
                    {
                        Directory.CreateDirectory(uploadImagePath);
                    }
                    else
                    {
                        string fileName = Path.GetFileName(path);
                        destFilePath = Path.Combine(uploadImagePath, fileName);
                        // imagePath = destFilePath; // + fileName;

                        File.Copy(path, destFilePath, true);
                        // customerForm.profileImagePicBx.Image = new Bitmap(destFilePath);
                        // MessageBox.Show("Profile picture uploaded successfully...");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            return destFilePath;
                        
        }

    }
}
