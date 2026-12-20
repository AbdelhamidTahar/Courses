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

        private void Button1_ClickCopyTextInTextBoxToAnotherTextInTextBox(object sender, EventArgs e)
        {
            textBox2.Text= textBox1.Text;
        }

        private void Button2_ClickCopyTextInTextBoxToAnotherTextInTextBox(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
        }

        private void Button3_DeleteTextInTextBox1(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
        }





        private void DeleteTextInTextBoxOneAndTextBoxTow(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
            label1.Text = textBox1.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox1.Text = textBox2.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
            button1.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
            button1.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.Red;
            button1.BackColor = Color.Red;
            this.BackColor = Color.Red;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.White;
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Text = "koko";
            label1.ForeColor = Color.Orange;
            label1.BackColor = Color.Red;
            label1.Text = "Hamid";
        }
    }
}
