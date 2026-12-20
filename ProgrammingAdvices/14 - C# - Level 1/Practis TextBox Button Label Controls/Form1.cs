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


        private bool _IsTextBoxIsEmpty(TextBox CurruntTextBox)
        {
            return (CurruntTextBox.Text.Length == 0);
        }
        private bool _IsAnyTextBoxexIsEmpty(out string MessageError)
        {
            if (_IsTextBoxIsEmpty(textBox1))
            {
                MessageError = "Sorry\n Please Enter Your\n First Name.";
                return true;
            }

            if (_IsTextBoxIsEmpty(textBox2))
            {
                MessageError = "Sorry\n Please Enter Your\n Last Name.";
                return true;
            }

            if (_IsTextBoxIsEmpty(textBox3))
            {
                MessageError = "Sorry\n Please Enter Your\n Age.";
                return true;
            }

            if (_IsTextBoxIsEmpty(textBox4))
            {
                MessageError = "Sorry\n Please Enter Your\n Sex.";
                return true;
            }
            MessageError = "";
            return false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string MessageError = "";

            if(!_IsAnyTextBoxexIsEmpty(out MessageError))
            {
                label7.Text = MessageError;
                label7.Visible = false;
                

                label5.Text = textBox1.Text + ", " + textBox2.Text + ", \n" +
                textBox3.Text + ", " + textBox4.Text + ".";

                label5.Visible = true;
            }
            else
            {
                label7.Text = MessageError;
                label7.Visible = true;
                label7.ForeColor= Color.Red;

                label5.Text = string.Empty;
                label5.Visible = false;
            }


        }
    }
}
