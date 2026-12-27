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
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Boy.png");

            if (rbGirlImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Girl.png");

            if (rbBookImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Book.png");

            if (rbPenImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Pen.png");

        }

        private void _UpdateImageTitle()
        {
            if (rbBookImage.Checked)
                lblImageName.Text = "Book";

            if (rbBoyImage.Checked)
                lblImageName.Text = "Boy";

            if (rbPenImage.Checked)
                lblImageName.Text = "Pen";

            if (rbGirlImage.Checked)
                lblImageName.Text = "Girl";
        }
        private void _ShowImage(PictureBox CurrentPictureBox,string Path)
        {
            CurrentPictureBox.Image = Image.FromFile(@Path);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void rbBoyImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            _UpdateImageTitle();
        }

        private void ebGirlImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            _UpdateImageTitle();

        }

        private void rbBookImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            _UpdateImageTitle();
        }

        private void rbPenImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
            _UpdateImageTitle();
        }
    }
}
