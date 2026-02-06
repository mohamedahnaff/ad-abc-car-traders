using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABCCarTradersProject.CommonCode
{
    internal class AppClass
    {

        public static void appCloseFunc()
        {
            Application.Exit();
        }

        public static void formCloseFunc(Form formName)
        {
            formName.Close();
        }

        public static void appMinimizeFunc(Form formName)
        {
            formName.WindowState = FormWindowState.Minimized;
        }

        public static void formLoadInsidePanel(Form formName, Panel panelName)
        {
            // clear the panel
            panelName.Controls.Clear();

            // load form inside the panel
            formName.TopLevel = false;
            formName.AutoScroll = true;
            panelName.Controls.Add(formName);
            formName.FormBorderStyle = FormBorderStyle.None;
            formName.Dock = DockStyle.Fill;
            formName.Show();
        }

    }
}
