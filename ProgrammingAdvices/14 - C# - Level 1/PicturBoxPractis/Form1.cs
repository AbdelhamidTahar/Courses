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
using static System.Net.Mime.MediaTypeNames;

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

        private bool _IsMaxIndex(byte Index)
        {
            return (Index == 3);
        }
        private void _UpdateImageWithNext()
        {
            btnBackImage.Enabled = true;


            if (NumberOfIimage == 0) 
                pictureBox1.Image = Resources.Boy;

            if(NumberOfIimage == 1)
                pictureBox1.Image = Resources.Girl;

            if (NumberOfIimage == 2)
                pictureBox1.Image = Resources.Book;

            if (NumberOfIimage == 3)
            { 
                pictureBox1.Image = Resources.Pen;
            }


            if (_IsMaxIndex(NumberOfIimage)) 
                {
                btnNextImage.Enabled = false;
                NumberOfIimage--;
                }
            else
                NumberOfIimage++;

        }

        private void _UpdateImageTitle(object sender)
        {
            lblImageName.Text = ((RadioButton)sender).Tag.ToString();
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

        byte NumberOfIimage = 0;

        private bool _IsFirstIndex(byte Index)
        {
            return (Index == 0);
        }

        private void _UpdateImageWithPrev()
        {

            btnNextImage.Enabled = true;

            if (NumberOfIimage == 0)
                pictureBox1.Image = Resources.Boy;

            if (NumberOfIimage == 1)
                pictureBox1.Image = Resources.Girl;

            if (NumberOfIimage == 2)
                pictureBox1.Image = Resources.Book;

            if (NumberOfIimage == 3)
                pictureBox1.Image = Resources.Pen;


            if (_IsFirstIndex(NumberOfIimage)) 
               { btnBackImage.Enabled= false;
                NumberOfIimage++;
               }
            else
                NumberOfIimage--;

        }
        private void btnNextImage_Click(object sender, EventArgs e)
        {
            _UpdateImageWithNext();
        }

        private void btnBackImage_Click(object sender, EventArgs e)
        {
            _UpdateImageWithPrev();
        }


    }
}
