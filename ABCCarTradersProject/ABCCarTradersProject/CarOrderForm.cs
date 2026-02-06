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
    public partial class CarOrderForm : Form
    {

        private CarOrderConfigsClass carOrderConfigs = null;

        public Panel loadPanel {  get; set; }

        public CarOrderForm(Panel _loadPanel)
        {
            InitializeComponent();
            loadPanel = _loadPanel;
            new CarOrderConfigsClass(this);
        }
    }
}
