using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practif_for_controls_before_pizza_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            label1.Font = new Font(label1.Font.Name, label1.Font.Size+1, label1.Font.Style);
        }

        private void btnSubsFontSize_Click(object sender, EventArgs e)
        {
            label1.Font = new Font(label1.Font.Name, label1.Font.Size - 1, label1.Font.Style);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
