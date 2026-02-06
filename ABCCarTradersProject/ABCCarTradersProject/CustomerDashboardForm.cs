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
    public partial class CustomerDashboardForm : Form
    {

        private CustomerDashboardConfigsClass customerDashboardConfigs = null;
        public int customerId { get; set; }

        public CustomerDashboardForm(int _customerId)
        {
            InitializeComponent();
            customerId = _customerId;
            new CustomerDashboardConfigsClass(this);
            this.Size = new System.Drawing.Size(1000, 600);
        }
    }
}
