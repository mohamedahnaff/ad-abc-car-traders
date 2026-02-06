using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCCarTradersProject
{
    class ReportConfigsClass : DBClass
    {
        public ReportForm reportForm { get; set; }

        public ReportConfigsClass(ReportForm _reportForm)
        {
            reportForm = _reportForm;
            bool item = false;

            reportForm.carSalesCompoBtn.Click += (object sender, EventArgs e) =>
            {
                item = false;
                reportForm.reportItemLbl.Text = "Car Sales Details";
            };
            reportForm.sparePartsSalesCompoBtn.Click += (object sender, EventArgs e) =>
            {
                item = true;
                reportForm.reportItemLbl.Text = "Spare Parts Sales Details";
            };

            reportForm.fromDatePicker.TextChanged += (object sender, EventArgs e) =>
            {
                if (item)
                {
                    getSparePartsSales();
                }
                else
                {
                    getCarSales();
                }
            };

            reportForm.toDatePicker.TextChanged += (object sender, EventArgs e) =>
            {
                if (item)
                {
                    getSparePartsSales();
                }
                else
                {
                    getCarSales();
                }
            };

        }

        private void getCarSales()
        {
            string sql = $"SELECT * FROM CarBillPayment WHERE payment_date >= '{reportForm.fromDatePicker.Text}' AND payment_date <= '{reportForm.toDatePicker.Text}'";
            loadDataInDataGridView(sql, reportForm.reportTableDgv);
        }
        private void getSparePartsSales()
        {
            string sql = $"SELECT * FROM SparePartsBillPayment WHERE payment_date >= '{reportForm.fromDatePicker.Text}' AND payment_date <= '{reportForm.toDatePicker.Text}'";
            loadDataInDataGridView(sql, reportForm.reportTableDgv);
        }

    }
}
