using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TabIndex__Tabstop__and_New_Forms
{
    public partial class clsLoginSeccren : Form
    {
        public clsLoginSeccren()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //https://www.linkedin.com/pulse/one-windows-forms-class-many-understanding-objects-instances-tahar-hoqaf/

            Form HomeSeccren1 = new clsHome();
            HomeSeccren1.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form HomeSeccren1 = new clsHome();
            HomeSeccren1.ShowDialog();
        }
    }
}
