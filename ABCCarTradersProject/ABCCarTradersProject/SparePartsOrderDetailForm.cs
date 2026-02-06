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
    public partial class SparePartsOrderDetailForm : Form
    {

        public int sparePartsOrderId { get; set; }
        public Panel loadPanel { get; set; }

        private SparePartsOrderDetailConfigsClass sparePartsOrderDetailConfigs = null;

        public SparePartsOrderDetailForm(int _sparePartsOrderID, Panel _loadPanel)
        {
            InitializeComponent();
            sparePartsOrderId = _sparePartsOrderID;
            loadPanel = _loadPanel;
            new SparePartsOrderDetailConfigsClass(this);
        }
    }
}
