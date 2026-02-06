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
    public partial class SearchCarForm : Form
    {

        public int customerId { get; set; }

        private SearchCarConfigsClass searchCarConfigsClass = null;

        public SearchCarForm(int _customerId)
        {
            InitializeComponent();
            customerId = _customerId;
            new SearchCarConfigsClass(this);
        }
    }
}
