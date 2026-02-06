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
    public partial class SparePartsBillPaymentForm : Form
    {

        private SparePartsBillPaymentConfigsClass sparePartsBillPaymentConfigsClass = null;

        public Panel loadPanel { get; set; }

        public sparePartsBill sparePartsBill { get; set; }

        public SparePartsBillPaymentForm(Panel _loadPanel, sparePartsBill _sparePartsBill)
        {
            InitializeComponent();
            loadPanel = _loadPanel;
            sparePartsBill = _sparePartsBill;
            new SparePartsBillPaymentConfigsClass(this);
        }
    }
}
