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
    public partial class SparePartsOrderForm : Form
    {

        private SparePartsConfigsClass sparePartsConfigs = null;

        public Panel loadPanel {  get; set; }

        public SparePartsOrderForm(Panel _loadPanel)
        {
            InitializeComponent();
            new SparePartsOrderConfigsClass(this);
            loadPanel = _loadPanel;
        }
    }
}
