using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmPOS
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            // This runs for EVERY form
            this.Load += BaseForm_Load;
        }

        private void BaseForm_Load(object sender, System.EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Bounds = Screen.PrimaryScreen.Bounds; // full screen like till
        }
    }
}
