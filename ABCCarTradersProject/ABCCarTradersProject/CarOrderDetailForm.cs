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
    public partial class CarOrderDetailForm : Form
    {

        public int carOrderId { get; set; }
        public Panel loadPanel { get; set; }

        private CarOrderDetailConfigsClass carOrderDetailConfigs = null;

        public CarOrderDetailForm(int _carOrderId, Panel _loadPanel)
        {
            InitializeComponent();
            carOrderId = _carOrderId;
            loadPanel = _loadPanel;
            new CarOrderDetailConfigsClass(this);
        }
    }
}
