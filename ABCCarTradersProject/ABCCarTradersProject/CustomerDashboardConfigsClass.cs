using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ABCCarTradersProject
{

    class CustomerDashboardConfigsClass : DBClass
    {
        public int getCustomerId { get; set; }
        public string imagePath { get; set; }
        public decimal totalPurchasedAmount { get; set; }
        public decimal carPurchaseAmount { get; set; }
        public decimal sparePartsPurchaseAmount { get; set; }
        public decimal totalUnits { get; set; }
        public decimal carUnits { get; set; }
        public decimal sparePartsUnits { get; set; }

        public CustomerDashboardForm customerDashboardForm { get; set; }

        public CustomerDashboardConfigsClass(CustomerDashboardForm _customerDashboardForm)
        {
            try
            {
                customerDashboardForm = _customerDashboardForm;

                carPurchase();
                sparePartsPurchase();
                customerDashboardForm.totalAmountLbl.Text = totalPurchasedAmount.ToString();

                customerDashboardForm.exitLbl.Click += (object sender, EventArgs e) => AppClass.appCloseFunc();
                customerDashboardForm.minimizeLbl.Click += (object sender, EventArgs e) => AppClass.appMinimizeFunc(customerDashboardForm);


                getCustomerId = customerDashboardForm.customerId;

                purchasedAmountChart();
                unitsChart();

                string sql = $"SELECT * FROM Customer WHERE customer_id = {getCustomerId}";
                DataTable dt = getDataFromDB(sql);

                string firstName = dt.Rows[0]["first_name"].ToString();
                string lastName = dt.Rows[0]["last_name"].ToString();
                customerDashboardForm.customerNameLbl.Text = $"{firstName} {lastName}";

                imagePath = dt.Rows[0]["image_path"].ToString();
                customerDashboardForm.profileImagePicBx.Image = new Bitmap(imagePath);

                customerDashboardForm.carsBtn.Click += (object sender, EventArgs e) =>
                {
                    clearCompoPanel();
                    AppClass.formLoadInsidePanel(new SearchCarForm(getCustomerId), customerDashboardForm.loadPanel);
                    customerDashboardForm.titleNameLbl.Text = "Cars";
                };

                customerDashboardForm.carPartsBtn.Click += (object sender, EventArgs e) =>
                {
                    clearCompoPanel();
                    AppClass.formLoadInsidePanel(new SearchCarPartsForm(getCustomerId), customerDashboardForm.loadPanel);
                    customerDashboardForm.titleNameLbl.Text = "Spare Parts";
                };

                customerDashboardForm.homeBtn.Click += (object sender, EventArgs e) =>
                {
                    clearCompoPanel();
                    customerDashboardForm.loadPanel.Controls.Clear();
                    customerDashboardForm.loadPanel.Controls.Add(customerDashboardForm.homeDetailPanel);
                    customerDashboardForm.titleNameLbl.Text = "Dashboard";
                };


                customerDashboardForm.ordersBtn.Click += (object sender, EventArgs e) =>
                {
                    customerDashboardForm.orderCompoPanel.Visible = true;
                    customerDashboardForm.loadPanel.Controls.Clear();
                    customerDashboardForm.titleNameLbl.Text = "Orders";
                };
                customerDashboardForm.carOrderCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new CustomerCarOrderForm(customerDashboardForm.loadPanel, getCustomerId), customerDashboardForm.loadPanel);
                };
                customerDashboardForm.sparePartsOrderCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new CustomerSparePartsOrderForm(customerDashboardForm.loadPanel, getCustomerId), customerDashboardForm.loadPanel);
                };

                customerDashboardForm.logoutBtn.Click += (object sender, EventArgs e) =>
                {
                    clearCompoPanel();
                    customerDashboardForm.Hide();
                    new LoginPage().Show();
                };

                customerDashboardForm.settingBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new CustomerSettingForm(), customerDashboardForm.loadPanel);
                    customerDashboardForm.titleNameLbl.Text = "Settings";
                };


            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearCompoPanel()
        {
            customerDashboardForm.orderCompoPanel.Visible = false;
        }

        private void carPurchase()
        {

            try
            {
                string sql = $"SELECT * FROM CarBillPayment CBP JOIN CarOrder CO ON CBP.car_order_id_fk = CO.car_order_id WHERE CO.customer_id_fk = {customerDashboardForm.customerId}";
                DataTable dt = getDataFromDB(sql);

                carPurchaseAmount = 0;
                carUnits = 0;

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal amount = decimal.Parse(row["grand_total"].ToString());
                        carPurchaseAmount += amount;
                        int units = int.Parse(row["total_units"].ToString());
                        carUnits += units;
                    }
                    totalPurchasedAmount += carPurchaseAmount;
                    totalUnits += carUnits;
                    customerDashboardForm.todayCarAmountLbl.Text = totalPurchasedAmount.ToString();
                    customerDashboardForm.totalCarUnitsLbl.Text = carUnits.ToString();
                    customerDashboardForm.totalunitsLbl.Text = totalUnits.ToString();
                }
                else
                {
                    customerDashboardForm.todayCarAmountLbl.Text = "0.00";
                    customerDashboardForm.totalCarUnitsLbl.Text = "0";
                    customerDashboardForm.totalunitsLbl.Text = "0.00";

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void sparePartsPurchase()
        {
            try
            {
                string sql = $"SELECT * FROM SparePartsBillPayment SPBP JOIN SparePartsOrder SPO ON SPBP.spare_parts_order_id_fk = SPO.spare_parts_order_id WHERE SPO.customer_id_fk = {customerDashboardForm.customerId}";
                DataTable dt = getDataFromDB(sql);

                sparePartsPurchaseAmount = 0;
                sparePartsUnits = 0;

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal amount = decimal.Parse(row["grand_total"].ToString());
                        sparePartsPurchaseAmount += amount;
                        int units = int.Parse(row["total_units"].ToString());
                        sparePartsUnits += units;
                    }
                    totalPurchasedAmount += sparePartsPurchaseAmount;
                    totalUnits += sparePartsUnits;
                    customerDashboardForm.totalSparePartsAmountLbl.Text = sparePartsPurchaseAmount.ToString();
                    customerDashboardForm.totalSparePartsUnitsLbl.Text = sparePartsUnits.ToString();
                    customerDashboardForm.totalunitsLbl.Text = totalUnits.ToString();
                }
                else
                {
                    customerDashboardForm.totalSparePartsAmountLbl.Text = "0.00";
                    customerDashboardForm.totalSparePartsUnitsLbl.Text = "0";
                    customerDashboardForm.totalunitsLbl.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void purchasedAmountChart()
        {
            customerDashboardForm.amountChart.Series.Clear();
            Series series = new Series
            {
                Name = "Total Purchased Amount",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Pie
            };

            customerDashboardForm.amountChart.Series.Add(series);

            series.Points.AddXY("Car", carPurchaseAmount);
            series.Points.AddXY("Parts", sparePartsPurchaseAmount);

            customerDashboardForm.amountChart.Titles.Add("Total Purchsed Amount");
        }

        private void unitsChart()
        {
            customerDashboardForm.unitsChart.Series.Clear();
            Series series = new Series
            {
                Name = "Total Purchased Units",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Pie
            };

            customerDashboardForm.unitsChart.Series.Add(series);

            series.Points.AddXY("Car", carUnits);
            series.Points.AddXY("Parts", sparePartsUnits);

            customerDashboardForm.unitsChart.Titles.Add("Total Purchased Units");
        }


    }
}
