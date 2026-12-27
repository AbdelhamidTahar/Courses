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
            if(rbBoyImage.Checked)
                _ShowImage(pictureBox1,@"C:\Users\HP\Desktop\Images\Images\Boy.png");
        }

        private void ebGirlImage_CheckedChanged(object sender, EventArgs e)
        {
            if (ebGirlImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Girl.png");

        }

        private void rbBookImage_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBookImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Book.png");

        }

        private void rbPenImage_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPenImage.Checked)
                _ShowImage(pictureBox1, @"C:\Users\HP\Desktop\Images\Images\Pen.png");

        }
    }
}
