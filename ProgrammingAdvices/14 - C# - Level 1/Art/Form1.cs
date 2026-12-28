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



        private void _DrawingClock(PaintEventArgs e)
        {
            Color ColorPen = Color.FromArgb(255, 0, 0, 0);

            Pen MyBlackPen = new Pen(ColorPen);
            MyBlackPen.Width = 10;

            MyBlackPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Custom;


            MyBlackPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            MyBlackPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            //sercal.
            e.Graphics.DrawEllipse(MyBlackPen, 100, 50, 200, 150);

            MyBlackPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Custom;

            //Seconds.Red
            MyBlackPen.Color = Color.FromArgb(255, 255, 0, 0);
            e.Graphics.DrawLine(MyBlackPen, 200, 120, 200, 65);

            // Menuts.Green.
            MyBlackPen.Color = Color.FromArgb(255, 0, 255, 0);
            e.Graphics.DrawLine(MyBlackPen, 200, 120, 250, 120);

            //Hours.
            MyBlackPen.Color = Color.FromArgb(255, 0, 0, 0);
            e.Graphics.DrawLine(MyBlackPen, 200, 120, 260, 170);
        }

        private void _DrawingStar(PaintEventArgs e)
        {
            Color Purpel = Color.FromArgb(128,200, 10, 100);
            Pen StarPen = new Pen(Purpel);

            StarPen.Width = 5;

            StarPen.StartCap = System.Drawing.Drawing2D.LineCap.DiamondAnchor;
            StarPen.EndCap = System.Drawing.Drawing2D.LineCap.DiamondAnchor;

            e.Graphics.DrawLine(StarPen, 400, 150, 700, 150);


            e.Graphics.DrawLine(StarPen, 400, 150, 700, 300);
            e.Graphics.DrawLine(StarPen, 700, 150, 400, 300);

            e.Graphics.DrawLine(StarPen, 400, 300, 550, 50);
            e.Graphics.DrawLine(StarPen, 700, 300, 550, 50);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            _DrawingClock(e);
            _DrawingStar(e);

        }
    }
}
