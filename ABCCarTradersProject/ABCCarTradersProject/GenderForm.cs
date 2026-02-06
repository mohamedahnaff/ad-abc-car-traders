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
    public partial class GenderForm : Form
    {

        private GenderConfigsClass genderConfigs = null;

        public GenderForm()
        {
            InitializeComponent();
            new GenderConfigsClass(this);
        }
    }
}
