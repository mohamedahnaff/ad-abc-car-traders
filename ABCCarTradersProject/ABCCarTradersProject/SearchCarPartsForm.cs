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
    public partial class SearchCarPartsForm : Form
    {
        public int customerId { get; set; }

        private SearchCarPartConfigsClass searchCarPartConfigs = null;

        public SearchCarPartsForm(int _customerId)
        {
            InitializeComponent();
            customerId = _customerId;
            new SearchCarPartConfigsClass(this);
        }
    }
}
