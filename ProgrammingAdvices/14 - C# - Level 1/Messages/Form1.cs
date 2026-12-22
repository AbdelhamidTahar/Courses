using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Messages
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is simpel Message.");
        }

        private void btnShowNormalMessageWithTitle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is simpel Message.","First Title");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("This is simpel Message.", "First Title", MessageBoxButtons.OKCancel);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("This is simpel Message.", "First Title", MessageBoxButtons.OKCancel) == DialogResult.OK )
            {
                
                MessageBox.Show("This is simpel Message."); 
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show
            ("This is simpel Message.",
            "First Title",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Asterisk);

            MessageBox.Show
            ("This is simpel Message.",
            "First Title",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Error);

            MessageBox.Show
           ("This is simpel Message.",
           "First Title",
           MessageBoxButtons.OKCancel,
           MessageBoxIcon.Exclamation);

            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.Hand);

            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.Information);


            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.None);


            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.Question);


            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.Stop);


            MessageBox.Show
          ("This is simpel Message.",
          "First Title",
          MessageBoxButtons.OKCancel,
          MessageBoxIcon.Warning);


       

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show
            ("This is simpel Message.",
            "First Title",
            MessageBoxButtons.AbortRetryIgnore,
            MessageBoxIcon.Warning,MessageBoxDefaultButton.Button3);
        }
    }
}
