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
    public partial class CustomerSparePartsBillPaymentForm : Form
    {


        private CustomerSparePartsBillPaymentConfigsClass sparePartsBillPaymentConfigsClass = null;

        public int customerId { get; set; }

        public Panel loadPanel { get; set; }

        public sparePartsBill sparePartsBill { get; set; }

        public CustomerSparePartsBillPaymentForm(Panel _panel, sparePartsBill _sparePartsBill, int _customerId)
        {
            InitializeComponent();
            customerId = _customerId;
            loadPanel = _panel;
            sparePartsBill = _sparePartsBill;
            new CustomerSparePartsBillPaymentConfigsClass(this);
        }
    }
}
