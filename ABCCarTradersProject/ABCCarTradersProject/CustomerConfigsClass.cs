using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ABCCarTradersProject
{
    class CustomerConfigsClass : DBClass
    {
        public int customerId {  get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public DateTime dob { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string primaryPhoneNo { get; set; }
        public string secondaryPhoneNo { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string imagePath { get; set; }

        public CustomerForm customerForm {  get; set; }

        public CustomerConfigsClass(CustomerForm _customerForm)
        {
            customerForm = _customerForm;
            viewAll();

            string sql = $"SELECT * FROM Gender";
            loadFKInComboBox(sql, customerForm.genderIdCmb, "gender_type", "gender_id");
            customerForm.addBtn.Click += (object sender, EventArgs e) => save();
            customerForm.updateBtn.Click += (object sender, EventArgs e) => update();
            customerForm.deleteBtn.Click += (object sender, EventArgs e) => delete();
            customerForm.customerTableDgv.CellClick += cellClick;

            // Profile Picture
            customerForm.uploadImageBtn.Click += (object sender, EventArgs e) =>
            {
                imagePath = uploadImage("CustomerProfiles");
                customerForm.profileImagePicBx.Image = new Bitmap(imagePath);
            };

            customerForm.clearBtn.Click += (object sender, EventArgs e) => clearAll();

            customerForm.setupBtn.Click += (object sender, EventArgs e) =>
            {
                if (string.IsNullOrEmpty(customerForm.foodTxt.Text) || string.IsNullOrEmpty(customerForm.placeTxt.Text) || string.IsNullOrEmpty(customerForm.colorTxt.Text))
                {
                    MessageBox.Show("Enter the all field!");
                }
                else
                {
                    updateSecurity();
                    clearAll();
                    customerForm.customerSecurityPanel.Visible = false;
                    viewAll();
                }
            };

            customerForm.searchBxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                searchCustomer();
            };

        }

        private void save()
        {
            string sql = $"INSERT INTO Customer (first_name, last_name, dob, address, email, primary_phone_no, secondary_phone_no, username, password, image_path, gender_id) VALUES ('{customerForm.firstNameTxt.Text}', '{customerForm.lastNameTxt.Text}', '{customerForm.dobDatePicker.Text}', '{customerForm.addressTxt.Text}', '{customerForm.emailTxt.Text}', '{customerForm.primaryPhoneNoTxt.Text}', '{customerForm.secondaryPhoneNoTxt.Text}', '{customerForm.usernameTxt.Text}', '{customerForm.passwordTxt.Text}', '{imagePath}', {customerForm.genderIdCmb.SelectedValue})";
            execute(sql, executeType.save);
            viewAll();

            username = customerForm.usernameTxt.Text;

            clearAll();

            customerForm.customerSecurityPanel.Dock = DockStyle.Fill;
            customerForm.customerSecurityPanel.Visible = true;
        }

        private void update()
        {
            string sql = $"UPDATE Customer SET first_name = '{customerForm.firstNameTxt.Text}', last_name = '{customerForm.lastNameTxt.Text}', dob = '{customerForm.dobDatePicker.Text}', address = '{customerForm.addressTxt.Text}', email = '{customerForm.emailTxt.Text}', primary_phone_no = '{customerForm.primaryPhoneNoTxt.Text}', secondary_phone_no = '{customerForm.secondaryPhoneNoTxt.Text}', username = '{customerForm.usernameTxt.Text}', password = '{customerForm.passwordTxt.Text}', image_path = '{imagePath}', gender_id = {customerForm.genderIdCmb.SelectedValue} WHERE customer_id = {customerForm.customerIdTxt.Text}";
            execute(sql, executeType.update);
            viewAll();
        }

        private void delete()
        {
            string sql = $"DELETE FROM Customer WHERE customer_id = {customerForm.customerIdTxt.Text}";
            execute(sql, executeType.delete);
            viewAll();
        }

        private void viewAll()
        {
            string sql = $"SELECT * FROM Customer";
            loadDataInDataGridView(sql, customerForm.customerTableDgv);
        }

        private void searchCustomer()
        {
            string sql = $"SELECT * FROM Customer WHERE first_name LIKE '{customerForm.searchBxTxt.Text}%' OR last_name LIKE '{customerForm.searchBxTxt.Text}%' OR customer_id LIKE '{customerForm.searchBxTxt.Text}%'";
            loadDataInDataGridView(sql, customerForm.customerTableDgv);
        }

        private void cellClick(object sender, DataGridViewCellEventArgs e)
        {
            customerForm.profileImagePicBx.Image = null;

            int rowIndex = e.RowIndex;

            try
            {
                if (rowIndex > -1)
                {
                    DataGridView dgv = (DataGridView)sender;
                    DataGridViewRow selectedRow = dgv.Rows[rowIndex];

                    customerId = int.Parse(selectedRow.Cells["customer_id"].Value.ToString());
                    firstName = selectedRow.Cells["first_name"].Value.ToString();
                    lastName = selectedRow.Cells["last_name"].Value.ToString();
                    dob = DateTime.Parse(selectedRow.Cells["dob"].Value.ToString());
                    address = selectedRow.Cells["address"].Value.ToString();
                    email = selectedRow.Cells["email"].Value.ToString();
                    primaryPhoneNo = selectedRow.Cells["primary_phone_no"].Value.ToString();
                    secondaryPhoneNo = selectedRow.Cells["secondary_phone_no"].Value.ToString();
                    username = selectedRow.Cells["username"].Value.ToString();
                    password = selectedRow.Cells["password"].Value.ToString();
                    imagePath = selectedRow.Cells["image_path"].Value.ToString();

                    // Get Profile Picture
                    customerForm.profileImagePicBx.Image = new Bitmap(imagePath);
                    customerForm.customerIdTxt.Text = customerId.ToString();
                    customerForm.firstNameTxt.Text = firstName.ToString();
                    customerForm.lastNameTxt.Text = lastName.ToString();
                    customerForm.dobDatePicker.Text = dob.ToString();
                    customerForm.addressTxt.Text = address.ToString();
                    customerForm.emailTxt.Text = email.ToString();
                    customerForm.primaryPhoneNoTxt.Text = primaryPhoneNo.ToString();
                    customerForm.secondaryPhoneNoTxt.Text = secondaryPhoneNo.ToString();
                    customerForm.usernameTxt.Text = username.ToString();
                    customerForm.passwordTxt.Text = password.ToString();
                }
            }
            catch (ArgumentException argEx)
            {
                Console.WriteLine(argEx.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void clearAll()
        {
            customerForm.customerIdTxt.Clear();
            customerForm.firstNameTxt.Clear();
            customerForm.lastNameTxt.Clear();
            customerForm.addressTxt.Clear();
            customerForm.emailTxt.Clear();
            customerForm.primaryPhoneNoTxt.Clear();
            customerForm.secondaryPhoneNoTxt.Clear();
            customerForm.usernameTxt.Clear();
            customerForm.passwordTxt.Clear();
            customerForm.profileImagePicBx.Image = null;

            customerForm.foodTxt.Clear();
            customerForm.placeTxt.Clear();
            customerForm.colorTxt.Clear();
        }

        // This method for password recovery for customer
        private void updateSecurity()
        {
            string sql = $"UPDATE Customer SET favorite_food = '{customerForm.foodTxt.Text}', favorite_place = '{customerForm.placeTxt.Text}', favorite_color = '{customerForm.colorTxt.Text}' WHERE username = '{username}'";
            execute(sql, executeType.update);
        }

    }
}
