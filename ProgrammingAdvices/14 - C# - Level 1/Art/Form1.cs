using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Art
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color ColorPen =  Color.FromArgb(255, 0, 0, 0);
           
            Pen MyBlackPen= new Pen(ColorPen);
            MyBlackPen.Width = 25;

            MyBlackPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;


            MyBlackPen.StartCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
            MyBlackPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //sercal.
            e.Graphics.DrawEllipse(MyBlackPen, 100, 50, 400, 300);

            //Seconds.Red
            MyBlackPen.Color = Color.FromArgb(255, 255, 0, 0);
            e.Graphics.DrawLine(MyBlackPen, 300, 100, 300, 200);

            // Menuts.Green.
            MyBlackPen.Color = Color.FromArgb(255, 0, 255, 0);
            e.Graphics.DrawLine(MyBlackPen, 200, 120, 300, 200);

            //Hours.
            MyBlackPen.Color = Color.FromArgb(255, 0, 0, 0);
            e.Graphics.DrawLine(MyBlackPen, 400, 280, 300, 200);


        }
    }
}
