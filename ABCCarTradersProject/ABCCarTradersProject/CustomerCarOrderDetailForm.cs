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
    public partial class CustomerCarOrderDetailForm : Form
    {
        public int carOrderId { get; set; }
        public int customerId { get; set; }
        public Panel loadPanel { get; set; }

        private CustomerCarOrderDetailConfigsClass customerCarOrderDetailConfigsClass = null;

        public CustomerCarOrderDetailForm(Panel _panel, int _carOrderId, int _customerId)
        {
            InitializeComponent();
            carOrderId = _carOrderId;
            loadPanel = _panel;
            customerId = _customerId;
            new CustomerCarOrderDetailConfigsClass(this);
        }
    }
}
