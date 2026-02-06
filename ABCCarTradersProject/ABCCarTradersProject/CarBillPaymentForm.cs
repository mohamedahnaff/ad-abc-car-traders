using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    public partial class CarBillPaymentForm : Form
    {

        private CarBillPaymentConfigsClass carBillPaymentConfigs = null;

        public Panel loadPanel { get; set; }

        public carBill carBill { get; set; }

        public CarBillPaymentForm(Panel _loadPanel, carBill _carBill)
        {
            InitializeComponent();
            loadPanel = _loadPanel;
            carBill = _carBill;
            new CarBillPaymentConfigsClass(this);
        }
    }
}
