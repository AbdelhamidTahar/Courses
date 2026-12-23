using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckBox__RadioButton__GroupBox__and_Tag
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Done","Done Message",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btnConfirm.Enabled = chkYes.Checked;
            chkNo.Checked = !chkYes.Checked;
        }

        private void chkNo_CheckedChanged(object sender, EventArgs e)
        {
            chkYes.Checked = !chkNo.Checked;
        }

        private void btnConfirm2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(radioButton1.Checked.ToString());
        }
    }
}
