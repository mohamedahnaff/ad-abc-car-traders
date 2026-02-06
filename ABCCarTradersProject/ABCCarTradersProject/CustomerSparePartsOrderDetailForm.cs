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
    public partial class CustomerSparePartsOrderDetailForm : Form
    {

        public int sparePartsOrderId { get; set; }
        public int customerId { get; set; }
        public Panel loadPanel { get; set; }

        private CustomerSparePartsOrderDetailConfigsClass sparePartsOrderDetailConfigs = null;

        public CustomerSparePartsOrderDetailForm(Panel _panel, int _sparePartsOrderId, int _customerId)
        {
            InitializeComponent();
            loadPanel = _panel;
            sparePartsOrderId = _sparePartsOrderId;

            new CustomerSparePartsOrderDetailConfigsClass(this);
            customerId = _customerId;
        }
    }
}
