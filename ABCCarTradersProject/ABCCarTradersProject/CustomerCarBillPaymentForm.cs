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
    public partial class CustomerCarBillPaymentForm : Form
    {

        private CustomerCarBillPaymentConfigsClass customerCarBillPaymentConfigs = null;

        public int customerId { get; set; }

        public Panel loadPanel { get; set; }

        public carBill carBill { get; set; }

        public CustomerCarBillPaymentForm(Panel _loadPanel, carBill _carBill, int _customerId)
        {
            InitializeComponent();
            customerId = _customerId;
            loadPanel = _loadPanel;
            carBill = _carBill;
            new CustomerCarBillPaymentConfigsClass(this);
        }
    }
}
