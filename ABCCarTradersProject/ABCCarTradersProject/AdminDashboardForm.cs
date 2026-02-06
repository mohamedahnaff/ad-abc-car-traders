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
    public partial class AdminDashboardForm : Form
    {

        private AdminDashboardConfigsClass adminDashboardConfigs = null;
        public int adminId { get; set; }

        public AdminDashboardForm(int _adminId)
        {
            InitializeComponent();
            adminId = _adminId;
            new AdminDashboardConfigsClass(this);
            this.Size = new System.Drawing.Size(1200, 1000);
        }
    }
}
