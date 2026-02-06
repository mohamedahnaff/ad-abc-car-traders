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
using System.Xml.Linq;

namespace ABCCarTradersProject
{
    class AdminDashboardConfigsClass : DBClass
    {
        public int getAdminId { get; set; }
        public string imagePath { get; set; }
        public decimal allCarSales { get; set; }
        public decimal allSparePartsSales { get; set; }
        public decimal allSalesAmount { get; set; }
        public int soldCarUnits { get; set; }
        public decimal soldSparePartsUnits { get; set; }
        public decimal totalSoldUnits { get; set; }

        public AdminDashboardForm adminDashboardForm {  get; set; }

        carBill carBill;
        sparePartsBill sparePartsBill;
        
        public AdminDashboardConfigsClass(AdminDashboardForm _adminDashboardForm)
        {
            try
            {
                adminDashboardForm = _adminDashboardForm;

                adminDashboardForm.homeDetailPanel.Visible = true;
                carSaleDetails();
                sparePartsSaleDetails();
                adminDashboardForm.totalSalesLbl.Text = allSalesAmount.ToString();

                adminDashboardForm.exitLbl.Click += (object sender, EventArgs e) => AppClass.appCloseFunc();
                adminDashboardForm.minimizeLbl.Click += (object sender, EventArgs e) => AppClass.appMinimizeFunc(adminDashboardForm);



                getAdminId = adminDashboardForm.adminId;
                Console.WriteLine(getAdminId);
                string sql = $"SELECT * FROM Admin WHERE admin_id = {getAdminId}";
                DataTable dt = getDataFromDB(sql);

                string firstName = dt.Rows[0]["first_name"].ToString();
                string lastName = dt.Rows[0]["last_name"].ToString();
                adminDashboardForm.adminNameLbl.Text = $"{firstName} {lastName}";

                imagePath = dt.Rows[0]["image_path"].ToString();
                adminDashboardForm.profileImagePicBx.Image = new Bitmap(imagePath);

                alertCarQuantity();
                alertSparePartQuantity();


                adminDashboardForm.homeBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    adminDashboardForm.loadPanel.Controls.Add(_adminDashboardForm.homeDetailPanel);
                    adminDashboardForm.titleNameLbl.Text = "Dashboard";
                };
                adminDashboardForm.carsBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    navPanelLoad(adminDashboardForm.carsComponentPanel);
                    adminDashboardForm.titleNameLbl.Text = "Cars";
                };
                adminDashboardForm.brandCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new BrandForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.modelCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new ModelForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.colorCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new ColorForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.modelAndColorCompoBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new ModelColorForm(), adminDashboardForm.loadPanel);
                };


                adminDashboardForm.sparePartsBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    AppClass.formLoadInsidePanel(new SparePartsForm(), adminDashboardForm.loadPanel);
                    adminDashboardForm.titleNameLbl.Text = "Spare Parts";
                };


                adminDashboardForm.ordersBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    navPanelLoad(adminDashboardForm.ordersComponentPanel);
                    adminDashboardForm.titleNameLbl.Text = "Orders";
                };
                adminDashboardForm.carOrdersBrn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new CarOrderForm(adminDashboardForm.loadPanel), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.sparePartsOrdersBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new SparePartsOrderForm(adminDashboardForm.loadPanel), adminDashboardForm.loadPanel);
                };


                adminDashboardForm.customerBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    AppClass.formLoadInsidePanel(new CustomerForm(), adminDashboardForm.loadPanel);
                    adminDashboardForm.titleNameLbl.Text = "Customers";
                };

                adminDashboardForm.carPaymentsBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new CarBillPaymentForm(adminDashboardForm.loadPanel, carBill), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.sparePartsPayementsBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new SparePartsBillPaymentForm(adminDashboardForm.loadPanel, sparePartsBill), adminDashboardForm.loadPanel);
                };


                adminDashboardForm.settingBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    navPanelLoad(adminDashboardForm.settingsComponentPanel);
                    adminDashboardForm.titleNameLbl.Text = "Setting";
                };
                adminDashboardForm.paymentTypeBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new PaymentTypeForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.genderBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new GenderForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.orderStatusBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new OrderStatusForm(), adminDashboardForm.loadPanel);
                };
                adminDashboardForm.fuelTypeBtn.Click += (object sender, EventArgs e) =>
                {
                    AppClass.formLoadInsidePanel(new FuelTypeForm(), adminDashboardForm.loadPanel);
                };


                adminDashboardForm.reportBtn.Click += (object sender, EventArgs e) =>
                {
                    navPanelView();
                    AppClass.formLoadInsidePanel(new ReportForm(), adminDashboardForm.loadPanel);
                    adminDashboardForm.titleNameLbl.Text = "Reports";
                };

                adminDashboardForm.logoutBtn.Click += (object sender, EventArgs e) =>
                {
                    adminDashboardForm.Hide();
                    new LoginPage().Show();
                };

                salesChart();
                unitsChart();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void navPanelLoad(Panel panelName)
        {
            Panel navBar = adminDashboardForm.componentNavPanel;

            // clear the panel
            navBar.Visible = true;
            navBar.Controls.Clear();

            // load navigations
            navBar.Controls.Add(panelName);
            panelName.Dock = DockStyle.Fill;
            panelName.Visible = true;
        }

        private void navPanelView()
        {
            adminDashboardForm.componentNavPanel.Visible = false;
            adminDashboardForm.loadPanel.Controls.Clear();
        }

        private void carSaleDetails()
        {

            try
            {
                DateTime currentDate = DateTime.Today;
                string formattedDate = currentDate.ToString("yyyy-MM-dd");

                string sql = $"SELECT * FROM CarBillPayment CBP JOIN CarOrder CO ON CBP.car_order_id_fk = CO.car_order_id WHERE payment_date LIKE '{formattedDate}%'";
                DataTable dt = getDataFromDB(sql);

                allCarSales = 0;
                soldCarUnits = 0;

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal amount = decimal.Parse(row["grand_total"].ToString());
                        allCarSales += amount;
                        int units = int.Parse(row["total_units"].ToString());
                        soldCarUnits += units;
                    }
                    allSalesAmount += allCarSales;
                    totalSoldUnits += soldCarUnits;
                    adminDashboardForm.todayCarSalesLbl.Text = allCarSales.ToString();
                    adminDashboardForm.soldCarUnitsLbl.Text = soldCarUnits.ToString();
                    adminDashboardForm.totalSoldUnitsLbl.Text = totalSoldUnits.ToString();
                }
                else
                {
                    adminDashboardForm.todayCarSalesLbl.Text = "0.00";
                    adminDashboardForm.soldCarUnitsLbl.Text = "0";
                    adminDashboardForm.totalSoldUnitsLbl.Text = "0.00";
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void sparePartsSaleDetails()
        {

            try
            {
                DateTime currentDate = DateTime.Today;
                string formattedDate = currentDate.ToString("yyyy-MM-dd");

                string sql = $"SELECT * FROM SparePartsBillPayment SPBP JOIN SparePartsOrder SPO ON SPBP.spare_parts_order_id_fk = SPO.spare_parts_order_id WHERE payment_date LIKE '{formattedDate}%'";
                DataTable dt = getDataFromDB(sql);

                allSparePartsSales = 0;
                soldSparePartsUnits = 0;

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal amount = decimal.Parse(row["grand_total"].ToString());
                        allSparePartsSales += amount;
                        int units = int.Parse(row["total_units"].ToString());
                        soldSparePartsUnits += units;
                    }
                    allSalesAmount += allSparePartsSales;
                    totalSoldUnits += soldSparePartsUnits;
                    adminDashboardForm.todaySparePartsSalesLbl.Text = allSparePartsSales.ToString();
                    adminDashboardForm.soldSparePartsUnitsLbl.Text = soldSparePartsUnits.ToString();
                    adminDashboardForm.totalSoldUnitsLbl.Text = totalSoldUnits.ToString();
                }
                else
                {
                    adminDashboardForm.todaySparePartsSalesLbl.Text = "0.00";
                    adminDashboardForm.soldSparePartsUnitsLbl.Text = "0";
                    adminDashboardForm.totalSoldUnitsLbl.Text = "0.00";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void salesChart()
        {
            adminDashboardForm.salesChart.Series.Clear();
            Series series = new Series
            {
                Name = "Today Sales",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Pie
            };

            adminDashboardForm.salesChart.Series.Add(series);

            series.Points.AddXY("Car", allCarSales);
            series.Points.AddXY("Parts", allSparePartsSales);

            adminDashboardForm.salesChart.Titles.Add("Today Sales Details");
        }

        private void unitsChart()
        {
            adminDashboardForm.unitsChart.Series.Clear();
            Series series = new Series
            {
                Name = "Today Sold Units",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Pie
            };

            adminDashboardForm.unitsChart.Series.Add(series);

            series.Points.AddXY("Car", soldCarUnits);
            series.Points.AddXY("Parts", soldSparePartsUnits);

            adminDashboardForm.unitsChart.Titles.Add("Today Sold Units");
        }

        private void alertCarQuantity()
        {
            string sql = $"SELECT model_id AS ID, model AS Model, brand AS Brand, MC.remaining AS Qty FROM Model M JOIN ModelColor MC ON MC.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id WHERE MC.remaining <= 3";
            loadDataInDataGridView(sql, adminDashboardForm.carAlertDgv);
        }

        private void alertSparePartQuantity()
        {
            string sql = $"SELECT spare_parts_id AS ID, model AS Model, name AS Name, SP.remaining AS Qty FROM SpareParts SP JOIN Model M ON SP.model_id_fk = M.model_id WHERE SP.remaining <= 5";
            loadDataInDataGridView(sql, adminDashboardForm.sparePartAlertDgv);
        }

    }
}
