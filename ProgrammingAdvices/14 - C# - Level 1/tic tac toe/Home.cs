using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tic_tac_toe
{
    public partial class clsfrmHome : Form
    {
        public clsfrmHome()
        {
            InitializeComponent();
        }

        private void _DrawGridCells(Pen CurrentPen, PaintEventArgs e)
        {
            CurrentPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            CurrentPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(CurrentPen, 285, 100, 800, 100);
            e.Graphics.DrawLine(CurrentPen, 285, 200, 800, 200);
            e.Graphics.DrawLine(CurrentPen, 285, 300, 800, 300);

            e.Graphics.DrawLine(CurrentPen, 430, 20, 430, 400);
            e.Graphics.DrawLine(CurrentPen, 640, 20, 640, 400);

        }
        private void clsfrmHome_Paint(object sender, PaintEventArgs e)
        {
            Color WhiteColor = Color.FromArgb(255, 255, 255, 255);

            Pen WhinePen= new Pen(WhiteColor);
            WhinePen.Width = 10;
            _DrawGridCells(WhinePen, e);


        }
    }
}
