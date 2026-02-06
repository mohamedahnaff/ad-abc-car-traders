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
    public partial class CustomerSparePartsOrderForm : Form
    {

        private CustomerSparePartsOrderConfigsClass customerSparePartsOrderConfigsClass = null;


        public Panel loadPanel { get; set; }
        public int customerId { get; set; }

        public CustomerSparePartsOrderForm(Panel _panel, int _customerId)
        {
            InitializeComponent();
            loadPanel = _panel;
            customerId = _customerId;
            new CustomerSparePartsOrderConfigsClass(this);
        }
    }
}
