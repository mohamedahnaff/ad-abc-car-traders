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
    public partial class SecurityMechanismForm : Form
    {

        public string username { get; set; }

        private SecurityMechanismConfigsClass SecurityMechanismConfigs = null;

        public SecurityMechanismForm(string _username)
        {
            InitializeComponent();
            username = _username;
            new SecurityMechanismConfigsClass(this);
        }
    }
}
