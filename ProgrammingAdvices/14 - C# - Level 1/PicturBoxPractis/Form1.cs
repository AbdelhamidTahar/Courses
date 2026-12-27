using PicturBoxPractis.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PicturBoxPractis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void _UpdateImage()
        {
            if (rbBoyImage.Checked)
                pictureBox1.Image = Resources.Boy;

            if (rbGirlImage.Checked)
                pictureBox1.Image = Resources.Girl;

            if (rbBookImage.Checked)
                pictureBox1.Image = Resources.Book;

            if (rbPenImage.Checked)
                pictureBox1.Image = Resources.Pen;

        }

        private void _UpdateImageTitle(object sender)
        {
            lblImageName.Text = ((RadioButton)sender).Tag.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void rbBoyImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
           // lblImageName.Text=((RadioButton)sender).Tag.ToString();

            _UpdateImageTitle(sender);
        }

        private void ebGirlImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            // lblImageName.Text=((RadioButton)sender).Tag.ToString();

            _UpdateImageTitle(sender);

        }

        private void rbBookImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            // lblImageName.Text=((RadioButton)sender).Tag.ToString();

            _UpdateImageTitle(sender);
        }

        private void rbPenImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            // lblImageName.Text=((RadioButton)sender).Tag.ToString();

            _UpdateImageTitle(sender);
        }
    }
}
