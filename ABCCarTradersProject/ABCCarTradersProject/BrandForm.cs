using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject
{
    public partial class BrandForm : Form
    {

        private BrandConfigsClass brandConfigs = null;

        public BrandForm()
        {
            InitializeComponent();
            new BrandConfigsClass(this);
        }
    }
}
