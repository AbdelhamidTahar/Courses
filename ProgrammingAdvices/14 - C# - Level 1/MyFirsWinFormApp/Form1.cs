using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirsWinFormApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
        }

        private void Button2_CopyTextBoxText1ToTexBoxText2(object sender, EventArgs e)
        {
            //button1_Click(sender, e);
            textBox2.Text = textBox1.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Text = string.Empty;
        }

        private void button5_Click(object sender, EventArgs e)
        {
           // button3_Click(sender, e);
           // button4_Click(sender, e);
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }
    }
}
