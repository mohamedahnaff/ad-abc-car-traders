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
    public partial class SparePartsForm : Form
    {

        private SparePartsConfigsClass sparePartsConfigs = null;

        public SparePartsForm()
        {
            InitializeComponent();
            new SparePartsConfigsClass(this);
        }

        private void addBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
