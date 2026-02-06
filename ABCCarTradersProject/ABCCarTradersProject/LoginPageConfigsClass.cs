using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class LoginPageConfigsClass : DBClass
    {

        public int customerId { get; set; }
        public int adminId { get; set; }

        public string username { get; set; }
        public string password { get; set; }
        public LoginPage myForm { get; set; }

        public DataTable forgotPasswordDetail { get; set; }


        public LoginPageConfigsClass(LoginPage _form) 
        {

            myForm = _form;
            myForm.loginBtn.Click += (object sender, EventArgs e) => loginFunc();
            myForm.exitLbl.Click += (object sender, EventArgs e) => AppClass.appCloseFunc();
            myForm.minimizeLbl.Click += (object sender, EventArgs e) => AppClass.appMinimizeFunc(myForm);
            myForm.usernameTxt.TextChanged += (object sender, EventArgs e) => 
            {
                myForm.validationIndicatorLbl.Visible = false;
                myForm.usernameIndicatorLbl.Visible = false;
            };
            myForm.passwordTxt.TextChanged += (object sender, EventArgs e) =>
            {
                myForm.validationIndicatorLbl.Visible = false;
                myForm.passwordIndicatorLbl.Visible = false;
            };

            myForm.createNewAccountBtn.Click += (object sender, EventArgs e) =>
            {
                myForm.Hide();
                new CustomerRegistrationForm().Show();
            };

            // Set password as show and hide
            bool showPassword = false;
            myForm.showPasswordPicBx.Click += (object sender, EventArgs e) =>
            {
                if (showPassword)
                {
                    showPassword = false;
                    myForm.showPasswordPicBx.Image = new Bitmap("D:\\My Course\\Degree\\Semester 01\\Course Works\\Application Development\\AD Project\\Project\\ABCCarTradersProject\\ABCCarTradersProject\\Resources\\Show Password.png");
                    myForm.passwordTxt.UseSystemPasswordChar = true;
                }
                else
                {
                    myForm.showPasswordPicBx.Image = new Bitmap("D:\\My Course\\Degree\\Semester 01\\Course Works\\Application Development\\AD Project\\Project\\ABCCarTradersProject\\ABCCarTradersProject\\Resources\\Hide Password.png");
                    myForm.passwordTxt.UseSystemPasswordChar = false;
                    showPassword = true;
                }

            };

            myForm.forgotPasswordLbl.Click += (object sender, EventArgs e) =>
            {
                username = myForm.usernameTxt.Text;

                if (username != "")
                {
                    if (!myForm.loginAsAdminChkBx.Checked)
                    {
                        try
                        {
                            string sql = $"SELECT * FROM Customer WHERE username = '{username}'";
                            DataTable dt = getDataFromDB(sql);

                            if (dt.Rows.Count > 0)
                            {
                                myForm.forgotPasswordPanel.Visible = true;
                                myForm.forgotPasswordPanel.Dock = DockStyle.Fill;
                                forgotPasswordDetail = dt;
                            }
                            else
                            {
                                MessageBox.Show("Invalid username!");
                                myForm.usernameTxt.Clear();
                                myForm.usernameIndicatorLbl.Visible = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Contact with your IT department!");
                    }
                }
                else
                {
                    MessageBox.Show("Enter the username");
                    myForm.usernameIndicatorLbl.Visible = true;
                }
            };


            myForm.nextBtn.Click += (object sender, EventArgs e) =>
            {
                string food = myForm.favoriteFoodTxt.Text;
                string place = myForm.favoritePlaceTxt.Text;
                string color = myForm.favoriteColorTxt.Text;
                string phoneNo = myForm.primaryPhoneNoTxt.Text;

                string dtFood = forgotPasswordDetail.Rows[0]["favorite_food"].ToString();
                string dtPlace = forgotPasswordDetail.Rows[0]["favorite_place"].ToString();
                string dtColor = forgotPasswordDetail.Rows[0]["favorite_color"].ToString();
                string dtPhoneNo = forgotPasswordDetail.Rows[0]["primary_phone_no"].ToString();

                if (food.ToLower() == dtFood && place.ToLower() == dtPlace && color.ToLower() == dtColor && phoneNo == dtPhoneNo)
                {
                    myForm.forgotPasswordPanel.Visible = false;
                    myForm.setPasswordPanel.Visible = true;
                    myForm.setPasswordPanel.Dock = DockStyle.Fill;
                }
                else
                {
                    MessageBox.Show("Something not matching...");
                }
            };

            myForm.backBtn.Click += (object sender, EventArgs e) =>
            {
                myForm.forgotPasswordPanel.Visible = false;
            };

            myForm.updatePasswordBtn.Click += (object sender, EventArgs e) =>
            {
                string newPassword = myForm.newPasswordTxt.Text;

                if (newPassword != "")
                {
                    string updatePasswordSql = $"UPDATE Customer SET password = '{newPassword}' WHERE username = '{username}'";
                    execute(updatePasswordSql, executeType.update);

                    myForm.setPasswordPanel.Visible = false;
                    myForm.forgotPasswordPanel.Visible = false;

                }
                else
                {
                    myForm.newPasswordIndLbl.Visible = true;
                }

            };

            myForm.cancelBtn.Click += (object sender, EventArgs e) =>
            {
                myForm.forgotPasswordPanel.Visible = false;
                myForm.setPasswordPanel.Visible = false;
            };

        }

        private void loginFunc()
        {
            username = myForm.usernameTxt.Text.ToLower();
            password = myForm.passwordTxt.Text;

            if (!(string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password)))
            {
                if (string.IsNullOrEmpty(username))
                {
                    myForm.usernameIndicatorLbl.Visible = true;
                }
                else if (string.IsNullOrEmpty(password))
                {
                    myForm.passwordIndicatorLbl.Visible = true;
                }
                else
                {

                    if (myForm.loginAsAdminChkBx.Checked)
                    {
                        bool accessAdmin = getAccount("Admin", username, password);
                        if (accessAdmin)
                        {
                            Console.WriteLine("Login success...");
                            myForm.Hide();
                            new AdminDashboardForm(adminId).Show();
                        }
                        else
                        {
                            myForm.validationIndicatorLbl.Visible = true;
                        }
                    }
                    else
                    {
                        bool access = getAccount("Customer", username, password);
                        if (access)
                        {
                            Console.WriteLine("Login success...");
                            myForm.Hide();
                            new CustomerDashboardForm(customerId).Show();
                        }
                        else
                        {
                            myForm.validationIndicatorLbl.Visible = true;
                        }
                    }
                }
            }
            else
            {
                myForm.usernameIndicatorLbl.Visible = true;
                myForm.passwordIndicatorLbl.Visible = true;
            }
        }

        private bool getAccount(string entity, string _username, string _password)
        {
            bool access = false;

            try
            {
                string sql = $"SELECT * FROM {entity} WHERE username = '{_username}' AND password = '{_password}'";
                DataTable dt = getDataFromDB(sql);

                if (dt.Rows.Count > 0) 
                {
                    access = true;
                    if (entity == "Admin")
                    {
                        adminId = int.Parse(dt.Rows[0]["admin_id"].ToString());
                    }
                    else
                    {
                        customerId = int.Parse(dt.Rows[0]["customer_id"].ToString());
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            return access;
        }

    }
}
