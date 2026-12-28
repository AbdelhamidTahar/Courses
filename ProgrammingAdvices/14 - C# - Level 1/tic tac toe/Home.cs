using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tic_tac_toe.Properties;

namespace tic_tac_toe
{
    public partial class clsfrmHome : Form
    {
        public clsfrmHome()
        {
            InitializeComponent();
        }

        class clsPlayer
        {
            //Data Membars.
            string _Name;
            string _Symbol;
            bool _IsTurn ;
            Image _Image;

            //Setrs, Getrs.
            public string Name { get { return _Name; } set { _Name = value; } }
            public bool IsTurn { get { return _IsTurn; } set { _IsTurn = value; } }
            public string Symbol { get { return _Symbol; } }
            public Image Image { get { return _Image; } }


            public clsPlayer(string Name, string Synbol, Image SymbolImage)
            {
                _Name = Name;
                _Symbol = Synbol;
                _IsTurn = false;
                _Image = SymbolImage;
            }

        }

        class clslCell
        {
            bool _IsSelected;
            public bool IsSelected { get { return _IsSelected; } set { _IsSelected = value; } }
        }

        private void _DrawRows(Pen CurrentPen, PaintEventArgs e)
        {
            e.Graphics.DrawLine(CurrentPen, 285, 100, 800, 100);
            e.Graphics.DrawLine(CurrentPen, 285, 200, 800, 200);

        }

        private void _DrawCcolumns(Pen CurrentPen, PaintEventArgs e)
        {
            e.Graphics.DrawLine(CurrentPen, 430, 20, 430, 300);
            e.Graphics.DrawLine(CurrentPen, 640, 20, 640, 300);
        }

        private void _DrawGridCells(Pen CurrentPen, PaintEventArgs e)
        {
            CurrentPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            CurrentPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            _DrawRows(CurrentPen, e);
            _DrawCcolumns(CurrentPen, e);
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
