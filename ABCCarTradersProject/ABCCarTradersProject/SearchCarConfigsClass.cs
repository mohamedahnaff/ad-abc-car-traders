using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{

    public struct CarDetail
    {
        public int modelId { get; set; }
        public string imagePath { get; set; }
        public int quantity { get; set; }
        public int remaining { get; set; }
        public int unit { get; set; }
        public decimal price { get; set; }
        public decimal unitDiscount { get; set; }
        public decimal totalUnitDiscount { get; set; }
        public decimal grandTotal { get; set; }
        public int orderId { get; set; }
        public int selectCartId { get; set; }
        public int updateRemaining { get; set; }
        public decimal orderTotalAmount { get; set; }

    }

    internal class SearchCarConfigsClass : DBClass
    {
        CarDetail carDetail;        
        public SearchCarForm searchCarForm { get; set; }        
        public SearchCarConfigsClass(SearchCarForm _searchCarForm)
        {
            searchCarForm = _searchCarForm;
            Dictionary<string, int> carDetailMap = new Dictionary<string, int>();
            searchCarForm.searchBoxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                try
                {

                    DataTable dt = searchCarDetail();

                    if (dt != null)
                    {
                        searchCarForm.searchCarIndicator.Visible = false;
                        searchCarForm.searchListBx.Visible = true;
                        searchCarForm.searchListBx.Items.Clear();
                        carDetailMap.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            string displayCar = $"Brand: {row["brand"]} - Model: {row["model"]} - Year: {row["year"]} - Price: {row["sell_price"]}";
                            searchCarForm.searchListBx.Items.Add(displayCar);

                            carDetailMap[displayCar] = int.Parse(row["model_id"].ToString());
                        }
                    }
                    else
                    {
                        searchCarForm.searchListBx.Visible = false;
                        searchCarForm.searchCarIndicator.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            };
            searchCarForm.carCartDetailTableDgv.CellClick += cellClick;
            searchCarForm.searchListBx.SelectedIndexChanged += (object sender, EventArgs e) =>
            {
                try
                {

                    searchCarForm.quantityTxt.Text = "0";

                    if (searchCarForm.searchListBx.SelectedItem != null)
                    {
                        // Get the selected display string
                        string selectedCar = searchCarForm.searchListBx.SelectedItem.ToString();

                        // Retrieve the corresponding model_id from the dictionary
                        carDetail.modelId = carDetailMap[selectedCar];

                        string sql = $"SELECT * FROM Color C JOIN ModelColor MC ON C.color_id = MC.color_id_fk WHERE model_id_fk = {carDetail.modelId}";
                        loadFKInComboBox(sql, searchCarForm.colorCmb, "color", "model_color_id");

                        searchCarForm.searchListBx.Visible = false;

                        DataTable dt = searchCarDetail(carDetail.modelId);

                        searchCarForm.brandLbl.Text = dt.Rows[0]["brand"].ToString();
                        searchCarForm.modelLbl.Text = dt.Rows[0]["model"].ToString();
                        searchCarForm.yearLbl.Text = dt.Rows[0]["year"].ToString();
                        searchCarForm.priceLbl.Text = dt.Rows[0]["sell_price"].ToString();
                        searchCarForm.unitDiscountLbl.Text = dt.Rows[0]["unit_discount"].ToString();
                        searchCarForm.fuelTypeLbl.Text = dt.Rows[0]["fuel_type"].ToString();
                        searchCarForm.quantityLbl.Text = dt.Rows[0]["remaining"].ToString();
                        searchCarForm.descriptionLbl.Text = dt.Rows[0]["description"].ToString();

                        carDetail.quantity = int.Parse(searchCarForm.quantityLbl.Text);
                        carDetail.remaining = int.Parse(searchCarForm.quantityLbl.Text);

                        carDetail.unit = 0;

                        carDetail.price = decimal.Parse(searchCarForm.priceLbl.Text);
                        carDetail.unitDiscount = decimal.Parse(searchCarForm.unitDiscountLbl.Text);

                        carDetail.imagePath = dt.Rows[0]["image_path"].ToString();
                        searchCarForm.carImagePicBx.Image = new Bitmap(carDetail.imagePath);


                        searchCarForm.plusBtn.Enabled = true;
                        searchCarForm.minusBtn.Enabled = false;

                    }
                    else
                    {
                        MessageBox.Show("Contact your IT Department.");
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            searchCarForm.createOrderBtn.Click += (object sender, EventArgs e) =>
            {
                searchCarForm.createOrderBtn.Visible = false;
                searchCarForm.createOrderPanel.Visible = true;

                int checkOder = checkOrderEmpty();
                if (checkOder > 0)
                {
                    carDetail.orderId = checkOder;
                    decimal orderTotal = getOrderTotalAmount(checkOder);
                    if (orderTotal > 0)
                    {
                        searchCarForm.closeOrderBtn.Enabled = true;
                    }
                    else
                    {
                        searchCarForm.closeOrderBtn.Enabled = false;
                    }
                }
                else
                {
                    createCarOrder();
                    carDetail.orderId = checkOrderEmpty();
                }

                viewAllCartDetail();

            };

            searchCarForm.plusBtn.Click += (object sender, EventArgs e) =>
            {
                int quantity = int.Parse(searchCarForm.quantityTxt.Text);
                if (carDetail.quantity > quantity)
                {
                    quantity += 1;
                    carDetail.remaining -= 1;
                    searchCarForm.quantityTxt.Text = quantity.ToString();
                    searchCarForm.quantityLbl.Text = carDetail.remaining.ToString();
                    searchCarForm.minusBtn.Enabled = true;

                    decimal totalAmount = quantity * carDetail.price;
                    searchCarForm.totalAmountLbl.Text = totalAmount.ToString();

                    decimal totalDiscount = quantity * carDetail.unitDiscount;
                    searchCarForm.totalDiscountLbl.Text = totalDiscount.ToString();
                    carDetail.totalUnitDiscount = totalDiscount;

                    carDetail.grandTotal = totalAmount - totalDiscount;
                    searchCarForm.grandTotalLbl.Text = carDetail.grandTotal.ToString();

                    carDetail.unit = quantity;

                    searchCarForm.addToCartBtn.Enabled = true;
                }
                else
                {
                    searchCarForm.plusBtn.Enabled = false;
                    MessageBox.Show("Maximum quantity is " + quantity + "!");
                }
            };

            searchCarForm.minusBtn.Click += (object sender, EventArgs e) =>
            {
                int quantity = int.Parse(searchCarForm.quantityTxt.Text);
                if (quantity > 0)
                {
                    quantity -= 1;
                    carDetail.remaining += 1;
                    searchCarForm.quantityTxt.Text = quantity.ToString();
                    searchCarForm.quantityLbl.Text = carDetail.remaining.ToString();
                    searchCarForm.plusBtn.Enabled = true;

                    decimal totalAmount = quantity * carDetail.price;
                    searchCarForm.totalAmountLbl.Text = totalAmount.ToString();

                    decimal totalDiscount = quantity * carDetail.unitDiscount;
                    searchCarForm.totalDiscountLbl.Text = totalDiscount.ToString();
                    carDetail.totalUnitDiscount = totalDiscount;

                    carDetail.grandTotal = totalAmount - totalDiscount;
                    searchCarForm.grandTotalLbl.Text = carDetail.grandTotal.ToString();

                    carDetail.unit = quantity;

                    if(quantity <= 0)
                    {
                        searchCarForm.minusBtn.Enabled = false;
                        searchCarForm.addToCartBtn.Enabled = false;
                    }
                }
                else
                {
                    MessageBox.Show("Contact your IT Department.");
                }
            };

            searchCarForm.addToCartBtn.Click += (object sender, EventArgs e) =>
            {
                addToCartCar(carDetail.unit);
                searchCarForm.closeOrderBtn.Enabled = true;
                viewAllCartDetail();
                searchCarForm.quantityTxt.Text = "0";
                searchCarForm.addToCartBtn.Enabled = false;
                searchCarForm.plusBtn.Enabled = false;
                searchCarForm.minusBtn.Enabled = false;
            };

            searchCarForm.closeOrderBtn.Click += (object sender, EventArgs e) =>
            {
                placeOrder();
                searchCarForm.closeOrderBtn.Enabled = false;
                searchCarForm.addToCartBtn.Enabled = false;
                searchCarForm.createOrderPanel.Visible = false;
                searchCarForm.createOrderBtn.Visible = true;
                searchCarForm.carCartDetailTableDgv.DataSource = null;
            };

            searchCarForm.removeCartBtn.Click += (object sender, EventArgs e) =>
            {
                removeCart();
                viewAllCartDetail();
                searchCarForm.removeCartBtn.Enabled = false;
                searchCarForm.selectCartIdLbl.Text = "0";
                decimal orderTotal = getOrderTotalAmount(carDetail.orderId);
                if (orderTotal > 0)
                {
                    searchCarForm.closeOrderBtn.Enabled = true;
                }
                else
                {

                    searchCarForm.closeOrderBtn.Enabled = false;
                }
            };


        }

        private DataTable searchCarDetail()
        {
            string sqlSearchCar = $"SELECT * FROM Model M JOIN Brand B ON M.brand_id_fk = B.brand_id JOIN FuelType FT ON M.fuel_type_id_fk = FT.fuel_type_id JOIN ModelColor MC ON M.model_id = MC.model_id_fk WHERE M.model LIKE '%{searchCarForm.searchBoxTxt.Text}%' OR B.brand LIKE '%{searchCarForm.searchBoxTxt.Text}%'";
            DataTable dt = getDataFromDB(sqlSearchCar);

            return dt;
        }

        private DataTable searchCarDetail(int carId)
        {
            string sqlSearchCar = $"SELECT * FROM Model M JOIN Brand B ON M.brand_id_fk = B.brand_id JOIN FuelType FT ON M.fuel_type_id_fk = FT.fuel_type_id JOIN ModelColor MC ON M.model_id = MC.model_id_fk WHERE M.model_id = {carId}";
            DataTable dt = getDataFromDB(sqlSearchCar);

            return dt;
        }

        private void addToCartCar(int unit)
        {
            string carOrderDetailSql = $"INSERT INTO CarOrderDetail VALUES ({unit}, {carDetail.totalUnitDiscount}, {carDetail.grandTotal}, {searchCarForm.colorCmb.SelectedValue}, {carDetail.orderId})";
            string updateRemaining = $"UPDATE ModelColor SET remaining = {carDetail.remaining} WHERE model_color_id = {searchCarForm.colorCmb.SelectedValue}";

            execute(carOrderDetailSql, executeType.save);
            execute(updateRemaining, executeType.update);


            carDetail.orderTotalAmount += carDetail.grandTotal;
            searchCarForm.orderTotalAmountLbl.Text = carDetail.orderTotalAmount.ToString();
            clearAll();
        }

        private void placeOrder()
        {

            decimal totalDiscount = 0;
            decimal grandTotal = 0;
            int totalUnits = 0;

            string getCarOrderDetail = $"SELECT * FROM CarOrderDetail COD JOIN CarOrder CO ON COD.car_order_id_fk = CO.car_order_id WHERE CO.customer_id_fk = {searchCarForm.customerId} AND car_order_id_fk = {carDetail.orderId}";
            DataTable dt = getDataFromDB(getCarOrderDetail);
            foreach (DataRow row in dt.Rows)
            {
                decimal totalUnitDiscount = decimal.Parse(row["unit_discount"].ToString());
                totalDiscount += totalUnitDiscount;

                decimal totalAmount = decimal.Parse(row["total_amount"].ToString());
                grandTotal += totalAmount;

                int unit = int.Parse(row["unit"].ToString());
                totalUnits += unit;
            }

            string formattedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string updateCarOrderSql = $"UPDATE CarOrder SET total_discount = {totalDiscount}, grand_total = {grandTotal}, total_units = {totalUnits}, order_date_time = '{formattedDateTime}', order_status_id_fk = 1 WHERE car_order_id = {carDetail.orderId}";
            execute(updateCarOrderSql, executeType.update);

        }

        private void viewAllCartDetail()
        {
            string sql = $"SELECT car_order_detail_id AS ID, brand AS BRAND, model AS MODEL, year AS YEAR, fuel_type AS FUEL_TYPE, sell_price AS PRICE, M.unit_discount AS UNIT_DISCOUNT, unit AS UNIT, COD.unit_discount AS TOTAL_DISCOUNT, COD.total_amount AS TOTAL_AMOUNT FROM CarOrderDetail COD JOIN ModelColor MC ON COD.model_color_id_fk = MC.model_color_id JOIN Model M ON MC.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id JOIN FuelType FT ON M.fuel_type_id_fk = FT.fuel_type_id JOIN CarOrder CO ON COD.car_order_id_fk = CO.car_order_id WHERE CO.customer_id_fk = {searchCarForm.customerId} AND CO.car_order_id = {carDetail.orderId}";
            loadDataInDataGridView(sql, searchCarForm.carCartDetailTableDgv);
        }

        private void createCarOrder()
        {
            string formattedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string saveCarOrderSql = $"INSERT INTO CarOrder VALUES (0, 0, 0, '{formattedDateTime}', {searchCarForm.customerId}, 5)";
            execute(saveCarOrderSql, executeType.save);
        }

        private int checkOrderEmpty()
        {
            string getOrderId = $"SELECT car_order_id FROM CarOrder WHERE total_discount = 0 AND grand_total = 0 AND total_units = 0 AND customer_id_fk = {searchCarForm.customerId}";
            DataTable dt = getDataFromDB(getOrderId);
            if(dt.Rows.Count > 0)
            {
                int carOrderId = int.Parse(dt.Rows[0]["car_order_id"].ToString());
                carDetail.orderId = carOrderId;
                return carOrderId;
            }
            else
            {
                return 0;
            }
        }

        private void removeCart()
        {
            int currenQuantity = int.Parse(searchCarForm.remainingLbl.Text);
            int updateRemaining = (currenQuantity + carDetail.remaining);
            string updateSql = $"UPDATE ModelColor SET remaining = {updateRemaining}";
            execute(updateSql, executeType.update);


            string deleteSql = $"DELETE CarOrderDetail WHERE car_order_detail_id = {searchCarForm.selectCartIdLbl.Text}";
            execute(deleteSql, executeType.delete);

            clearAll();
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

                    carDetail.selectCartId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    carDetail.updateRemaining = int.Parse(selectedRow.Cells["UNIT"].Value.ToString());

                    searchCarForm.selectCartIdLbl.Text = carDetail.selectCartId.ToString();
                    searchCarForm.remainingLbl.Text = carDetail.updateRemaining.ToString();

                    searchCarForm.removeCartBtn.Enabled = true;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show("There is no data.");
            }
        }

        private void clearAll()
        {
            searchCarForm.brandLbl.Text = "Progress...";
            searchCarForm.modelLbl.Text = "Progress...";
            searchCarForm.yearLbl.Text = "Progress...";
            searchCarForm.fuelTypeLbl.Text = "Progress...";
            searchCarForm.priceLbl.Text = "Progress...";
            searchCarForm.unitDiscountLbl.Text = "Progress...";
            searchCarForm.quantityLbl.Text = "Progress...";
            searchCarForm.totalAmountLbl.Text = "Progress...";
            searchCarForm.totalDiscountLbl.Text = "Progress...";
            searchCarForm.carImagePicBx.Image = null;
            searchCarForm.searchBoxTxt.Text = null;
        }

        private decimal getOrderTotalAmount(int orderId)
        {
            string sql = $"SELECT total_amount FROM CarOrderDetail WHERE car_order_id_fk = {orderId}";
            DataTable dt = getDataFromDB(sql);

            decimal orderTotal = 0;

            foreach (DataRow dr in dt.Rows)
            {
                decimal totalAmount = decimal.Parse(dr["total_amount"].ToString());
                orderTotal += totalAmount;
            }

            carDetail.orderTotalAmount  = orderTotal;

            searchCarForm.orderTotalAmountLbl.Text = carDetail.orderTotalAmount.ToString();

            return carDetail.orderTotalAmount;
        }

    }
}
