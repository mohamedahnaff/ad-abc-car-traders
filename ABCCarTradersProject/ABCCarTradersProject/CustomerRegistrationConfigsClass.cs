using ABCCarTradersProject.CommonCode;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace ABCCarTradersProject
{

    class CustomerRegistrationConfigsClass : DBClass
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public DateTime dob { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string primaryPhoneNo { get; set; }
        public string secondaryPhoneNo { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string confirmPassword { get; set; }

        public string imagePath { get; set; }
        public CustomerRegistrationForm myForm { get; set; }

        public CustomerRegistrationConfigsClass(CustomerRegistrationForm customerResgisterForm)
        {
            myForm = customerResgisterForm;

            string sql = $"SELECT * FROM Gender";
            loadFKInComboBox(sql, myForm.genderIdCmb, "gender_type", "gender_id");

            myForm.exitLbl.Click += (object sender, EventArgs e) => AppClass.appCloseFunc();
            myForm.minimizeLbl.Click += (object sender, EventArgs e) => AppClass.appMinimizeFunc(myForm);
            myForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                myForm.creatAccountPanel.Visible = false;
            };
            myForm.backToLoginBtn.Click += (object sender, EventArgs e) =>
            {
                myForm.Hide();
                new LoginPage().Show();
            };
            myForm.createAccountBtn.Click += (object sender, EventArgs e) =>
            {
                accountValidation();
                myForm.Hide();
                new SecurityMechanismForm(username).Show();
            };


            myForm.firstNameTxt.TextChanged += (object sender, EventArgs e) => myForm.firstNameIndLbl.Visible = false;
            myForm.lastNameTxt.TextChanged += (object sender, EventArgs e) => myForm.lastNameIndLbl.Visible = false;
            myForm.dobDatePicker.TextChanged += (object sender, EventArgs e) => myForm.dobIndLbl.Visible = false;
            myForm.addressTxt.TextChanged += (object sender, EventArgs e) => myForm.addressIndLbl.Visible = false;
            myForm.emailTxt.TextChanged += (object sender, EventArgs e) => myForm.emailIndLbl.Visible = false;
            myForm.primaryPhoneNoTxt.TextChanged += (object sender, EventArgs e) => myForm.primaryPhoneNoIndLbl.Visible = false;

            myForm.usernameTxt.TextChanged += (object sender, EventArgs e) => myForm.usernameIndicatorLbl.Visible = false;
            myForm.passwordTxt.TextChanged += (object sender, EventArgs e) => myForm.passwordIndicatorLbl.Visible = false;
            myForm.confirmPasswordTxt.TextChanged += (object sender, EventArgs e) => myForm.confirmPasswordIndicatorLbl.Visible = false;

            myForm.nextBtn.Click += (object sender, EventArgs e) =>
            {
                bool accountAccess = dataValidation();
                if (accountAccess)
                {
                    myForm.usernameTxt.Clear();
                    myForm.passwordTxt.Clear();
                    myForm.confirmPasswordTxt.Clear();
                    myForm.validationIndicatorLbl.Visible = false;
                    myForm.creatAccountPanel.Visible = true;
                }
                else
                {
                    MessageBox.Show("Enter the required field.");
                }
            };

            myForm.uploadImageBtn.Click += (object sender, EventArgs e) =>
            {
                imagePath = uploadImage("CustomerProfiles");
                myForm.profileImagePicBx.Image = new Bitmap(imagePath);
            };

        }

        private void accountValidation()
        {
            // bool status = false;
            username = myForm.usernameTxt.Text.ToLower();
            password = myForm.passwordTxt.Text;
            confirmPassword = myForm.confirmPasswordTxt.Text;

            if ((string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword)))
            {
                if (string.IsNullOrEmpty(username))
                {
                    myForm.usernameIndicatorLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(password))
                {
                    myForm.passwordIndicatorLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(confirmPassword))
                { 
                    myForm.confirmPasswordIndicatorLbl.Visible = true;
                }
            }
            else
            {
                if (password == confirmPassword)
                {
                    // status = true;
                    myForm.validationIndicatorLbl.Visible = false;
                    save();
                }
                else
                {
                    myForm.validationIndicatorLbl.Visible = true;
                }
            }
        }
                
        private void save()
        {
            try
            {
                string sql = $"INSERT INTO Customer(first_name, last_name, dob, address, email, primary_phone_no, secondary_phone_no, username, password, image_path, gender_id) VALUES ('{myForm.firstNameTxt.Text}', '{myForm.lastNameTxt.Text}', '{myForm.dobDatePicker.Text}', '{myForm.addressTxt.Text}', '{myForm.emailTxt.Text}', '{myForm.primaryPhoneNoTxt.Text}', '{myForm.secondaryPhoneNoTxt.Text}', '{myForm.usernameTxt.Text.ToLower()}', '{myForm.passwordTxt.Text}', '{imagePath}', {myForm.genderIdCmb.SelectedValue})";
                execute(sql, executeType.save);
                MessageBox.Show("Account created successfully...");               
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool dataValidation()
        {
            bool status = false;

            firstName = myForm.firstNameTxt.Text;
            lastName = myForm.lastNameTxt.Text;
            dob = DateTime.Parse(myForm.dobDatePicker.Value.Date.ToString());
            address = myForm.addressTxt.Text;
            email = myForm.emailTxt.Text;
            primaryPhoneNo = myForm.primaryPhoneNoTxt.Text;
            secondaryPhoneNo = myForm.secondaryPhoneNoTxt.Text;

            string gender = myForm.genderIdCmb.Text;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || (dob.ToString() == "1/1/1950 12:00:00 AM") || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(primaryPhoneNo))
            {
                if (string.IsNullOrEmpty(firstName))
                {
                    myForm.firstNameIndLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(lastName))
                {
                    myForm.lastNameIndLbl.Visible = true;
                }
                if (dob.ToString() == "1/1/1950 12:00:00 AM")
                {
                    myForm.dobIndLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(address))
                {
                    myForm.addressIndLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(email))
                {
                    myForm.emailIndLbl.Visible = true;
                }
                if (string.IsNullOrEmpty(primaryPhoneNo))
                {
                    myForm.primaryPhoneNoIndLbl.Visible = true;
                }
            }
            else
            {
                status = true;
            }

            return status;
        }

    }
}
