using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    class SecurityMechanismConfigsClass : DBClass
    {
        public string food { get; set; }
        public string place { get; set; }
        public string color { get; set; }

        public SecurityMechanismForm securityMechanismForm { get; set; }

        public SecurityMechanismConfigsClass(SecurityMechanismForm _securityMechanismForm)
        {
            securityMechanismForm = _securityMechanismForm;

            try
            {
                securityMechanismForm.finishSetupBtn.Click += (object sender, EventArgs e) =>
                {
                    if (dataValidation())
                    {
                        string sql = $"UPDATE Customer SET favorite_food = '{food.ToLower()}', favorite_place = '{place.ToLower()}', favorite_color = '{color.ToLower()}' WHERE username = '{securityMechanismForm.username}'";
                        execute(sql, executeType.update);
                        securityMechanismForm.Hide();
                        new LoginPage().Show();
                    }
                    else
                    {
                        MessageBox.Show("Enter the all field!", "Data Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        private bool dataValidation()
        {

            food = securityMechanismForm.foodTxt.Text;
            place = securityMechanismForm.placeTxt.Text;
            color = securityMechanismForm.colorTxt.Text;

            if (string.IsNullOrEmpty(food))
            {
                return false;
            }
            if (string.IsNullOrEmpty(place))
            {
                return false;
            }
            if (string.IsNullOrEmpty(color))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}
