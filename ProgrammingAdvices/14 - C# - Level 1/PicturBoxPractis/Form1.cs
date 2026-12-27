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

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"C:\Users\HP\Desktop\Images\Images\Boy.png");
        }

        private void rbBoyImage_CheckedChanged(object sender, EventArgs e)
        {
            if(rbBoyImage.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Users\HP\Desktop\Images\Images\Boy.png");
        }

        private void ebGirlImage_CheckedChanged(object sender, EventArgs e)
        {
            if (ebGirlImage.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Users\HP\Desktop\Images\Images\Girl.png");

        }

        private void rbBookImage_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBookImage.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Users\HP\Desktop\Images\Images\Book.png");

        }

        private void rbPenImage_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPenImage.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Users\HP\Desktop\Images\Images\Pen.png");

        }
    }
}
