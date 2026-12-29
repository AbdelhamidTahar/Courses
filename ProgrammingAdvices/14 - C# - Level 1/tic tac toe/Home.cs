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
            bool _IsTurn;
            Image _SymbolImage;

            //Setrs, Getrs.
            public string Name { get { return _Name; } set { _Name = value; } }
            public bool IsTurn { get { return _IsTurn; } set { _IsTurn = value; } }
            public string Symbol { get { return _Symbol; } }
            public Image SymbolImage { get { return _SymbolImage; } }


            public clsPlayer(string Name, string Synbol, bool IsTurn, Image SymbolImage)
            {
                _Name = Name;
                _Symbol = Synbol;
                _IsTurn = IsTurn;
                _SymbolImage = SymbolImage;
            }

        }

        class clslCell
        {
            bool _IsSelected;
            public bool IsSelected { get { return _IsSelected; } set { _IsSelected = value; } }

            public bool IsChecked()
            {
                return _IsSelected;
            }


            static public bool IsCellAvailable(clslCell CurrentCell)
            {
                return CurrentCell.IsChecked();
            }

            static public byte _GetCellIndex(object sender)
            {
                return Convert.ToByte(((PictureBox)sender).Tag);
            }

        }

        clsPlayer Player1 = new clsPlayer("Player1", "X", true, Resources.X);
        clsPlayer Player2 = new clsPlayer("Player2", "O", false, Resources.O);
        List<clslCell> Cells = new List<clslCell> { new clslCell(), new clslCell(), new clslCell(), 
                                                    new clslCell(), new clslCell(), new clslCell(),
                                                    new clslCell(), new clslCell(), new clslCell()};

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

            Pen WhinePen = new Pen(WhiteColor);
            WhinePen.Width = 10;

            _DrawGridCells(WhinePen, e);


        }
        private Image _GetSymbolImagePlayer(clsPlayer Player)
        {
            return Player.SymbolImage;
        }
        private void _UpdateImageCell(clsPlayer Player1, clsPlayer Player2, object sender)
        {
            if (Player1.IsTurn)
            {  ((PictureBox)sender).Image = _GetSymbolImagePlayer(Player1);
                return;
            }

            if (Player2.IsTurn)
            { ((PictureBox)sender).Image = _GetSymbolImagePlayer(Player2);
                return;
            }
    
        }
        private void _UpdateTurnPlayer(clsPlayer Player)
        {
            Player.IsTurn = !Player.IsTurn;
        }
        private void _UpdateTurnPlayers(clsPlayer Player1, clsPlayer Player2)
        {
            Player1.IsTurn = !Player1.IsTurn;
            Player2.IsTurn = !Player2.IsTurn;
        }

        private void _ShowMessage(string Title, string Message, MessageBoxIcon MessageType)
        {
            switch(MessageType)
            {
                case MessageBoxIcon.Error:
                    {
                        MessageBox.Show(Message,Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                case MessageBoxIcon.Information:
                    {
                        MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }
            }
        }
        private void _UpdateCell(clsPlayer Player1, clsPlayer Player2, object sender)
        {
            byte CellIndex = clslCell._GetCellIndex(sender);

            if (! clslCell.IsCellAvailable(Cells[CellIndex]) )
            {
                _UpdateImageCell(Player1, Player2, sender);
                _UpdateTurnPlayers(Player1, Player2);
                Cells[CellIndex].IsSelected = true;
            }
            else
            {
                _ShowMessage("Error", "Sorry This Cell Is Checked Already. \n Please Checked Another Cell.", MessageBoxIcon.Error);
            }

        }
        private string _GetPlayerRoundName()
        {
            return (Player1.IsTurn == true ? Player1.Name : Player2.Name);
        }
        private void _UpdatePlayerRoundName()
        {
            lblPlayerRoundName.Text= _GetPlayerRoundName();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            _UpdateCell(Player1, Player2, sender);
            _UpdatePlayerRoundName();
        }

        private void clsfrmHome_Load(object sender, EventArgs e)
        {
            _RestartPictureBoxesImages();
            _UpdatePlayerRoundName();

        }

        private void _RestartCellIsSelected(clslCell CurrentCell)
        {
            CurrentCell.IsSelected = false;
        }
        private void _RestartCellsIsSelected()
        {
            for(byte i =0; i < Cells.Count; i++) 
                _RestartCellIsSelected(Cells[i]);
        }





        private void _RestartPictureBoxeImage(PictureBox CurrentPicturBox)
        {
            CurrentPicturBox.Image = Resources.question_mark_;
        }
        private void _RestartPictureBoxesImages()
        {
            _RestartPictureBoxeImage(pictureBox0);
            _RestartPictureBoxeImage(pictureBox1);
            _RestartPictureBoxeImage(pictureBox2);
            _RestartPictureBoxeImage(pictureBox3);
            _RestartPictureBoxeImage(pictureBox4);
            _RestartPictureBoxeImage(pictureBox5);
            _RestartPictureBoxeImage(pictureBox6);
            _RestartPictureBoxeImage(pictureBox7);
            _RestartPictureBoxeImage(pictureBox8);
        }

        private void _RestarCells()
        {
            _RestartCellsIsSelected();
        }
        private void _RestartPlayer(clsPlayer CurrentPlayer)
        {
            CurrentPlayer.IsTurn = false;
        }
        private void _RestartPlayers()
        {
            _RestartPlayer(Player1);
            _RestartPlayer(Player2);
            Player1.IsTurn = true; 
        }


        
        private void _RestartGame()
        {
            _RestarCells();
            _RestartPictureBoxesImages();
            _RestartPlayers();
            _UpdatePlayerRoundName();
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            _RestartGame();
        }
    }

}
