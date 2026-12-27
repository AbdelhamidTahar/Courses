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

            if (ebGirlImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Girl.png");

            if (rbBookImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Book.png");

            if (rbPenImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Pen.png");

        }

        private void _ShowImage(PictureBox CurrentPictureBox,string Path)
        {
            CurrentPictureBox.Image = Image.FromFile(@Path);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _ShowImage(pictureBox1,@"C:\Users\HP\Desktop\Images\Images\Boy.png");
        }

        private void rbBoyImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
        }

        private void ebGirlImage_CheckedChanged(object sender, EventArgs e)
        {

            _UpdateImage();
        }

        private void rbBookImage_CheckedChanged(object sender, EventArgs e)
        {

            _UpdateImage();
        }

        private void rbPenImage_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateImage();
        }
    }
}
