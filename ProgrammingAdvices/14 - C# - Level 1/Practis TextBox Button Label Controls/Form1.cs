using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practis_TextBox_Button_Label_Controls
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label5.Text = textBox1.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            label5.Text = textBox2.Text;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            label5.Text += textBox3.Text;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            label5.Text += textBox4.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label5.Text = textBox1.Text + ", " + textBox2.Text + ", \n"  + 
                textBox3.Text + ", " + textBox4.Text + ".";

            label5.Visible = true;       
        }
    }
}
