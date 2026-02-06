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

    public struct carPartsDetail
    {
        public int sparePartsOrderId { get; set; }
        public float quantity { get; set; }
        public float remaining { get; set; }
        public decimal unitDiscount { get; set; }
        public decimal price { get; set; }
        public float cartUnits { get; set; }
        public string imagePath { get; set; }
        public int sparePartId { get; set; }
        public decimal totalDiscount { get; set; }
        public decimal grandTotal { get; set; }
        public decimal orderTotalAmount { get; set; }
        public float selectCartId { get; set; }
        public float updateRemaining { get; set; }


    }

    class SearchCarPartConfigsClass : DBClass
    {
        carPartsDetail carPartsDetail;
        public SearchCarPartsForm searchCarPartsForm { get; set; }
        public SearchCarPartConfigsClass(SearchCarPartsForm _searchCarPartsForm)
        {
            searchCarPartsForm = _searchCarPartsForm;
            Dictionary<string, int> sparePartDetailMap = new Dictionary<string, int>();

            searchCarPartsForm.searchBoxTxt.TextChanged += (object sender, EventArgs e) =>
            {
                try
                {

                    DataTable dt = searchCarPartsDetail();

                    if (dt != null)
                    {
                        searchCarPartsForm.searchCarIndicator.Visible = false;
                        searchCarPartsForm.searchListBx.Visible = true;
                        searchCarPartsForm.searchListBx.Items.Clear();
                        sparePartDetailMap.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            string displayCar = $"Brand: {row["brand"]} - Model: {row["model"]} - Spare Part: {row["name"]} - Price: {row["sell_price"]}";
                            searchCarPartsForm.searchListBx.Items.Add(displayCar);

                            sparePartDetailMap[displayCar] = int.Parse(row["spare_parts_id"].ToString());
                        }
                    }
                    else
                    {
                        searchCarPartsForm.searchListBx.Visible = false;
                        searchCarPartsForm.searchCarIndicator.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            };
            searchCarPartsForm.sparePartCartDetailTableDgv.CellClick += cellClick;
            searchCarPartsForm.searchListBx.SelectedIndexChanged += (object sender, EventArgs e) =>
            {
                try
                {
                    if (searchCarPartsForm.searchListBx.SelectedItem != null)
                    {
                        // Get the selected display string
                        string selectedSparePart = searchCarPartsForm.searchListBx.SelectedItem.ToString();

                        // Retrieve the corresponding model_id from the dictionary
                        carPartsDetail.sparePartId = sparePartDetailMap[selectedSparePart];

                        searchCarPartsForm.searchListBx.Visible = false;

                        DataTable dt = searchCarPartsDetail(carPartsDetail.sparePartId);

                        searchCarPartsForm.brandLbl.Text = dt.Rows[0]["brand"].ToString();
                        searchCarPartsForm.modelLbl.Text = dt.Rows[0]["model"].ToString();
                        searchCarPartsForm.sparePartLbl.Text = dt.Rows[0]["name"].ToString();
                        searchCarPartsForm.codeLbl.Text = dt.Rows[0]["code"].ToString();
                        searchCarPartsForm.warrantyDurationLbl.Text = dt.Rows[0]["warranty_duration"].ToString();
                        searchCarPartsForm.priceLbl.Text = dt.Rows[0]["sell_price"].ToString();
                        searchCarPartsForm.unitDiscountLbl.Text = dt.Rows[0]["unit_discount"].ToString();
                        searchCarPartsForm.currentQuantityLbl.Text = dt.Rows[0]["remaining"].ToString();
                        searchCarPartsForm.descriptionLbl.Text = dt.Rows[0]["description"].ToString();

                        carPartsDetail.quantity = int.Parse(searchCarPartsForm.currentQuantityLbl.Text);
                        carPartsDetail.remaining = int.Parse(searchCarPartsForm.currentQuantityLbl.Text);

                        carPartsDetail.cartUnits = 0;

                        carPartsDetail.price = decimal.Parse(searchCarPartsForm.priceLbl.Text);
                        carPartsDetail.unitDiscount = decimal.Parse(searchCarPartsForm.unitDiscountLbl.Text);

                        carPartsDetail.imagePath = dt.Rows[0]["image_path"].ToString();
                        searchCarPartsForm.carPartImagePicBx.Image = new Bitmap(carPartsDetail.imagePath);


                        searchCarPartsForm.plusBtn.Enabled = true;
                        searchCarPartsForm.minusBtn.Enabled = false;

                    }
                    else
                    {
                        MessageBox.Show("Contact your IT Department.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            searchCarPartsForm.createOrderBtn.Click += (object sender, EventArgs e) =>
            {
                searchCarPartsForm.createOrderBtn.Visible = false;
                searchCarPartsForm.createOrderPanel.Visible = true;

                int checkOder = checkOrderEmpty();
                if (checkOder > 0)
                {
                    carPartsDetail.sparePartsOrderId = checkOder;
                    decimal orderTotal = getOrderTotalAmount(checkOder);
                    if (orderTotal > 0)
                    {
                        searchCarPartsForm.closeOrderBtn.Enabled = true;
                    }
                    else
                    {
                        searchCarPartsForm.closeOrderBtn.Enabled = false;
                    }
                }
                else
                {
                    createCarOrder();
                    carPartsDetail.sparePartsOrderId = checkOrderEmpty();
                }

                viewAllCartDetail();

            };

            searchCarPartsForm.plusBtn.Click += (object sender, EventArgs e) =>
            {
                int quantity = int.Parse(searchCarPartsForm.quantityTxt.Text);
                if (carPartsDetail.quantity > quantity)
                {
                    quantity += 1;
                    carPartsDetail.remaining -= 1;
                    searchCarPartsForm.quantityTxt.Text = quantity.ToString();
                    searchCarPartsForm.currentQuantityLbl.Text = carPartsDetail.remaining.ToString();
                    searchCarPartsForm.minusBtn.Enabled = true;

                    decimal totalAmount = quantity * carPartsDetail.price;
                    searchCarPartsForm.totalAmountLbl.Text = totalAmount.ToString();

                    decimal totalDiscount = quantity * carPartsDetail.unitDiscount;
                    searchCarPartsForm.totalDiscountLbl.Text = totalDiscount.ToString();
                    carPartsDetail.totalDiscount = totalDiscount;

                    carPartsDetail.grandTotal = totalAmount - totalDiscount;
                    searchCarPartsForm.netTotalLbl.Text = carPartsDetail.grandTotal.ToString();

                    carPartsDetail.cartUnits = quantity;

                    searchCarPartsForm.addToCartBtn.Enabled = true;
                }
                else
                {
                    searchCarPartsForm.plusBtn.Enabled = false;
                    MessageBox.Show("Maximum quantity is " + quantity + "!");
                }
            };
            searchCarPartsForm.minusBtn.Click += (object sender, EventArgs e) =>
            {
                int quantity = int.Parse(searchCarPartsForm.quantityTxt.Text);
                if (quantity > 0)
                {
                    quantity -= 1;
                    carPartsDetail.remaining += 1;
                    searchCarPartsForm.quantityTxt.Text = quantity.ToString();
                    searchCarPartsForm.currentQuantityLbl.Text = carPartsDetail.remaining.ToString();
                    searchCarPartsForm.plusBtn.Enabled = true;

                    decimal totalAmount = quantity * carPartsDetail.price;
                    searchCarPartsForm.totalAmountLbl.Text = totalAmount.ToString();

                    decimal totalDiscount = quantity * carPartsDetail.unitDiscount;
                    searchCarPartsForm.totalDiscountLbl.Text = totalDiscount.ToString();
                    carPartsDetail.totalDiscount = totalDiscount;

                    carPartsDetail.grandTotal = totalAmount - totalDiscount;
                    searchCarPartsForm.netTotalLbl.Text = carPartsDetail.grandTotal.ToString();

                    carPartsDetail.cartUnits = quantity;

                    if (quantity <= 0)
                    {
                        searchCarPartsForm.minusBtn.Enabled = false;
                        searchCarPartsForm.addToCartBtn.Enabled = false;
                    }
                }
                else
                {
                    MessageBox.Show("Contact your IT Department.");
                }
            };

            searchCarPartsForm.addToCartBtn.Click += (object sender, EventArgs e) =>
            {
                addToCartCar(carPartsDetail.cartUnits);
                searchCarPartsForm.closeOrderBtn.Enabled = true;
                viewAllCartDetail();
                searchCarPartsForm.quantityTxt.Text = "0";
                searchCarPartsForm.addToCartBtn.Enabled = false;
                searchCarPartsForm.plusBtn.Enabled = false;
                searchCarPartsForm.minusBtn.Enabled = false;
            };
            searchCarPartsForm.closeOrderBtn.Click += (object sender, EventArgs e) =>
            {
                placeOrder();
                searchCarPartsForm.closeOrderBtn.Enabled = false;
                searchCarPartsForm.addToCartBtn.Enabled = false;
                searchCarPartsForm.createOrderPanel.Visible = false;
                searchCarPartsForm.createOrderBtn.Visible = true;
                searchCarPartsForm.sparePartCartDetailTableDgv.DataSource = null;
            };
            searchCarPartsForm.removeCartBtn.Click += (object sender, EventArgs e) =>
            {
                removeCart();
                viewAllCartDetail();
                searchCarPartsForm.removeCartBtn.Enabled = false;
                searchCarPartsForm.selectCartIdLbl.Text = "0";
                decimal orderTotal = getOrderTotalAmount(carPartsDetail.sparePartsOrderId);
                if (orderTotal > 0)
                {
                    searchCarPartsForm.closeOrderBtn.Enabled = true;
                }
                else
                {

                    searchCarPartsForm.closeOrderBtn.Enabled = false;
                }
            };
        }

        private DataTable searchCarPartsDetail()
        {
            string sqlSearchCarParts = $"SELECT * FROM SpareParts SP JOIN Model M ON SP.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id WHERE M.model LIKE '%{searchCarPartsForm.searchBoxTxt.Text}%' OR B.brand LIKE '%{searchCarPartsForm.searchBoxTxt.Text}%' OR SP.name LIKE '%{searchCarPartsForm.searchBoxTxt.Text}%'";
            DataTable dt = getDataFromDB(sqlSearchCarParts);

            return dt;
        }
        private DataTable searchCarPartsDetail(int sparePartId)
        {
            string sqlSearchCarParts = $"SELECT * FROM SpareParts SP JOIN Model M ON SP.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id WHERE SP.spare_parts_id = {sparePartId}";
            DataTable dt = getDataFromDB(sqlSearchCarParts);

            return dt;
        }

        private void addToCartCar(float units)
        {
            string carPartOrderDetailSql = $"INSERT INTO SparePartsOrderDetail VALUES ({units}, {carPartsDetail.totalDiscount}, {carPartsDetail.grandTotal}, {carPartsDetail.sparePartId}, {carPartsDetail.sparePartsOrderId})";
            string updateRemaining = $"UPDATE SpareParts SET remaining = {carPartsDetail.remaining} WHERE spare_parts_id = {carPartsDetail.sparePartId}";

            execute(carPartOrderDetailSql, executeType.save);
            execute(updateRemaining, executeType.update);


            carPartsDetail.orderTotalAmount += carPartsDetail.grandTotal;
            searchCarPartsForm.orderTotalAmountLbl.Text = carPartsDetail.orderTotalAmount.ToString();
            clearAll();
        }
        private void placeOrder()
        {

            decimal totalDiscount = 0;
            decimal grandTotal = 0;
            float totalUnits = 0;

            string getCarPartsOrderDetail = $"SELECT * FROM SparePartsOrderDetail SPOD JOIN SparePartsOrder SPO ON SPOD.spare_parts_order_id_fk = SPO.spare_parts_order_id WHERE SPO.customer_id_fk = {searchCarPartsForm.customerId} AND spare_parts_order_id_fk = {carPartsDetail.sparePartsOrderId}";
            DataTable dt = getDataFromDB(getCarPartsOrderDetail);
            foreach (DataRow row in dt.Rows)
            {
                decimal unitDiscount = decimal.Parse(row["unit_discount"].ToString());
                totalDiscount += unitDiscount;

                decimal totalAmount = decimal.Parse(row["total_amount"].ToString());
                grandTotal += totalAmount;

                float cartUnits = float.Parse(row["unit"].ToString());
                totalUnits += cartUnits;
            }

            string formattedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string updateCarPartsOrderSql = $"UPDATE SparePartsOrder SET total_units = {totalUnits}, total_discount = {totalDiscount}, grand_total = {grandTotal}, order_date_time = '{formattedDateTime}', order_status_id_fk = 1 WHERE spare_parts_order_id = {carPartsDetail.sparePartsOrderId}";
            execute(updateCarPartsOrderSql, executeType.update);

        }

        private void viewAllCartDetail()
        {
            string sql = $"SELECT spare_parts_order_detail_id AS ID, brand AS BRAND, model AS MODEL, warranty_duration AS WARRANTY_DURATION, SP.sell_price AS PRICE, SP.unit_discount AS UNIT_DISCOUNT, unit AS UNIT, SPOD.unit_discount AS TOTAL_DISCOUNT, total_amount AS TOTAL_AMOUNT FROM SparePartsOrderDetail SPOD JOIN SpareParts SP ON SPOD.spare_parts_id_fk = SP.spare_parts_id JOIN Model M ON SP.model_id_fk = M.model_id JOIN Brand B ON M.brand_id_fk = B.brand_id JOIN SparePartsOrder SPO ON SPOD.spare_parts_order_id_fk = SPO.spare_parts_order_id WHERE SPO.customer_id_fk = {searchCarPartsForm.customerId} AND SPO.spare_parts_order_id = {carPartsDetail.sparePartsOrderId}";
            loadDataInDataGridView(sql, searchCarPartsForm.sparePartCartDetailTableDgv);
        }

        private void createCarOrder()
        {
            string formattedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string saveCarOrderSql = $"INSERT INTO SparePartsOrder VALUES (0, 0, 0, '{formattedDateTime}', {searchCarPartsForm.customerId}, 5)";
            execute(saveCarOrderSql, executeType.save);
        }

        private int checkOrderEmpty()
        {
            string getOrderId = $"SELECT spare_parts_order_id FROM SparePartsOrder WHERE total_units = 0 AND total_discount = 0 AND grand_total = 0 AND customer_id_fk = {searchCarPartsForm.customerId}";
            DataTable dt = getDataFromDB(getOrderId);
            if (dt.Rows.Count > 0)
            {
                carPartsDetail.sparePartsOrderId = int.Parse(dt.Rows[0]["spare_parts_order_id"].ToString());
                return carPartsDetail.sparePartsOrderId;
            }
            else
            {
                return 0;
            }
        }
        private void removeCart()
        {
            float currenQuantity = float.Parse(searchCarPartsForm.remainingLbl.Text);
            float updateRemaining = (currenQuantity + carPartsDetail.remaining);
            string updateSql = $"UPDATE SpareParts SET remaining = {updateRemaining}";
            execute(updateSql, executeType.update);


            string deleteSql = $"DELETE SparePartsOrderDetail WHERE spare_parts_order_detail_id = {searchCarPartsForm.selectCartIdLbl.Text}";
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

                    carPartsDetail.selectCartId = int.Parse(selectedRow.Cells["ID"].Value.ToString());
                    carPartsDetail.updateRemaining = float.Parse(selectedRow.Cells["UNIT"].Value.ToString());

                    searchCarPartsForm.selectCartIdLbl.Text = carPartsDetail.selectCartId.ToString();
                    searchCarPartsForm.remainingLbl.Text = carPartsDetail.updateRemaining.ToString();

                    searchCarPartsForm.removeCartBtn.Enabled = true;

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
            searchCarPartsForm.brandLbl.Text = "Progress...";
            searchCarPartsForm.modelLbl.Text = "Progress...";
            searchCarPartsForm.sparePartLbl.Text = "Progress...";
            searchCarPartsForm.codeLbl.Text = "Progress...";
            searchCarPartsForm.warrantyDurationLbl.Text = "Progress...";
            searchCarPartsForm.priceLbl.Text = "Progress...";
            searchCarPartsForm.unitDiscountLbl.Text = "Progress...";
            searchCarPartsForm.currentQuantityLbl.Text = "Progress...";
            searchCarPartsForm.totalAmountLbl.Text = "Progress...";
            searchCarPartsForm.totalDiscountLbl.Text = "Progress...";
            searchCarPartsForm.carPartImagePicBx.Image = null;
            searchCarPartsForm.searchBoxTxt.Text = null;
        }

        private decimal getOrderTotalAmount(int orderId)
        {
            string sql = $"SELECT total_amount FROM SparePartsOrderDetail WHERE spare_parts_order_id_fk = {orderId}";
            DataTable dt = getDataFromDB(sql);

            decimal orderTotal = 0;

            foreach (DataRow dr in dt.Rows)
            {
                decimal totalAmount = decimal.Parse(dr["total_amount"].ToString());
                orderTotal += totalAmount;
            }

            carPartsDetail.orderTotalAmount = orderTotal;

            searchCarPartsForm.orderTotalAmountLbl.Text = carPartsDetail.orderTotalAmount.ToString();

            return carPartsDetail.orderTotalAmount;
        }
    }
}
