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
            bool _IsSelected = false;
            public bool IsSelected { get { return _IsSelected; } set { _IsSelected = value; } }

            public bool IsChecked()
            {
                return _IsSelected;
            }


            static public bool IsCellAvailable(clslCell CurrentCell)
            {
                return !CurrentCell.IsChecked();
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
            _UpdateTurnPlayer(Player1);
            _UpdateTurnPlayer(Player2);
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
        private bool _UpdateCell(clsPlayer Player1, clsPlayer Player2, object sender)
        {
            byte CellIndex = clslCell._GetCellIndex(sender);

            if (clslCell.IsCellAvailable(Cells[CellIndex]) )
            {
                Cells[CellIndex].IsSelected = true;
                return true;
            }
            else
            {
                return false;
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
        private bool _UpdatelblWinnerName(enGameStatus GameStatus)
        {
            if (GameStatus == enGameStatus.Win) 
            {
                lblWinnerName.Text = _GetPlayerRoundName();
                return true;
            }

            if (GameStatus == enGameStatus.InProgress)
            {
                lblWinnerName.Text = "In Progress";
                return false;
            }


            lblWinnerName.Text = "In Draw";
            return false;

        }
        private enGameStatus _UpdateGameStatus()
        {
            return _ChekGameStatus();

        }
        private void _DisabledPictureBox(PictureBox CurrentBox)
        {
            CurrentBox.Enabled = false;
        }
        private void _DisabledAllPictureBoxs()
        {
            _DisabledPictureBox(pictureBox0);
            _DisabledPictureBox(pictureBox1);
            _DisabledPictureBox(pictureBox2);
            _DisabledPictureBox(pictureBox3);
            _DisabledPictureBox(pictureBox4);
            _DisabledPictureBox(pictureBox5);
            _DisabledPictureBox(pictureBox6);
            _DisabledPictureBox(pictureBox7);
            _DisabledPictureBox(pictureBox8);

        }

        private void _EnabledPictureBox(PictureBox CurrentBox)
        {
            CurrentBox.Enabled = true;
        }
        private void _EnabledAllPictureBoxs()
        {
            _EnabledPictureBox(pictureBox0);
            _EnabledPictureBox(pictureBox1);
            _EnabledPictureBox(pictureBox2);
            _EnabledPictureBox(pictureBox3);
            _EnabledPictureBox(pictureBox4);
            _EnabledPictureBox(pictureBox5);
            _EnabledPictureBox(pictureBox6);
            _EnabledPictureBox(pictureBox7);
            _EnabledPictureBox(pictureBox8);
        }
        private void _ChangeCursorToNo()
        {
            this.Cursor = Cursors.No;
        }
        private void _ChangeCursorToDefult()
        {
            this.Cursor = Cursors.Default;
        }


 


        private void _PlayTurn(object sender)
        {
            if (_UpdateCell(Player1, Player2, sender))
            {
                _UpdateImageCell(Player1, Player2, sender);
                enGameStatus GameStatus = _UpdateGameStatus();

                if (GameStatus == enGameStatus.InProgress) 
                {
                    _UpdateTurnPlayers(Player1, Player2);
                    _UpdatePlayerRoundName();
                    _UpdatelblWinnerName(GameStatus);
                    return;
                }

                if (GameStatus == enGameStatus.Win)
                {
                    _UpdatelblWinnerName(GameStatus);
                    _ChangeCursorToNo();
                    _SelecteCellsWin();
                  
                    _DisabledAllPictureBoxs();
                    
                    _ShowMessage("Game Over", "Game Over", MessageBoxIcon.Information);
                    
                    return;
                }

                if (GameStatus == enGameStatus.Draw)
                {
                    _UpdatelblWinnerName(GameStatus);
                    _ChangeCursorToNo();
                    _DisabledAllPictureBoxs();
                    _ShowMessage("Game Over", "Game Over", MessageBoxIcon.Information);
                   
                    return;
                }
            }
            else
                _ShowMessage("Error", "Sorry This Cell Is Checked Already. \n Please Checked Another Cell.", MessageBoxIcon.Error);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }

        private void clsfrmHome_Load(object sender, EventArgs e)
        {
            _RestartPictureBoxesImages();
            _UpdatePlayerRoundName();

        }

        private void _RestartCell(clslCell CurrentCell)
        {
            CurrentCell.IsSelected = false;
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
            for (byte i = 0; i < Cells.Count; i++)
                _RestartCell(Cells[i]);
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
        private void _RestartPlayerRoundName()
        {
            _UpdatePlayerRoundName();

        }
        private void _RestartGame()
        {
            _ChangePictureBoxsBackColor();
            _RestartPictureBoxesImages();

            _RestarCells();
            _RestartPlayers();
            _RestartPlayerRoundName();

            _RestartlblWinnerName();

            _EnabledAllPictureBoxs();

            _ChangeCursorToDefult();
                
        }

        enum  enGameStatus { Win = 1, Draw = 2, InProgress = 3};
        private bool _IsSameImageInPictureBoxes(PictureBox PictureBox1, PictureBox PictureBox2, PictureBox PictureBox3)
        {
            if ((PictureBox1.Image == PictureBox2.Image) && (PictureBox2.Image == PictureBox3.Image))
                return true;

            return false;
        }
        private void _SelecteSameImageInPictureBoxes(PictureBox PictureBox1, PictureBox PictureBox2, PictureBox PictureBox3)
        {
            PictureBox1.BackColor = Color.Teal;
            PictureBox2.BackColor = Color.Teal;
            PictureBox3.BackColor = Color.Teal;
        }
        private void _SelecteCellsWin()
        {
            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox1, pictureBox2))
            {
                _SelecteSameImageInPictureBoxes(pictureBox0, pictureBox1, pictureBox2);
                    return;
            }

            if (_IsSameImageInPictureBoxes(pictureBox3, pictureBox4, pictureBox5))
            {
                _SelecteSameImageInPictureBoxes(pictureBox3, pictureBox4, pictureBox5);
                    return;
            }

            if (_IsSameImageInPictureBoxes(pictureBox6, pictureBox7, pictureBox8))
            {
                _SelecteSameImageInPictureBoxes(pictureBox6, pictureBox7, pictureBox8);
                    return;
            }



            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox3, pictureBox6))
            {
                _SelecteSameImageInPictureBoxes(pictureBox0, pictureBox3, pictureBox6);
                    return;
            }

            if (_IsSameImageInPictureBoxes(pictureBox1, pictureBox4, pictureBox7))
            {
                _SelecteSameImageInPictureBoxes(pictureBox1, pictureBox4, pictureBox7);
                    return;
            }

            if (_IsSameImageInPictureBoxes(pictureBox2, pictureBox5, pictureBox8))
            {
                _SelecteSameImageInPictureBoxes(pictureBox2, pictureBox5, pictureBox8);
                    return;
            }



            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox4, pictureBox8))
            {
                _SelecteSameImageInPictureBoxes(pictureBox0, pictureBox4, pictureBox8);
                    return;
            }

            if (_IsSameImageInPictureBoxes(pictureBox2, pictureBox4, pictureBox6))
            {
                _SelecteSameImageInPictureBoxes(pictureBox2, pictureBox4, pictureBox6);
                    return;
            }
        }

        private void _ChangePictureBoxBackColor(PictureBox CurrentPictureBox,Color BackColor)
        {
            CurrentPictureBox.BackColor= BackColor;
        }
        private void _ChangePictureBoxsBackColor()
        {
            _ChangePictureBoxBackColor(pictureBox0, Color.Black);
            _ChangePictureBoxBackColor(pictureBox1, Color.Black);
            _ChangePictureBoxBackColor(pictureBox2, Color.Black);
            _ChangePictureBoxBackColor(pictureBox3, Color.Black);
            _ChangePictureBoxBackColor(pictureBox4, Color.Black);
            _ChangePictureBoxBackColor(pictureBox5, Color.Black);
            _ChangePictureBoxBackColor(pictureBox6, Color.Black);
            _ChangePictureBoxBackColor(pictureBox7, Color.Black);
            _ChangePictureBoxBackColor(pictureBox8, Color.Black);
        }


        private bool _IsSameImageInPictureBoxesVertically()
        {
            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox1, pictureBox2))
                return true;

            if (_IsSameImageInPictureBoxes(pictureBox3, pictureBox4, pictureBox5))
                return true;

            if (_IsSameImageInPictureBoxes(pictureBox6, pictureBox7, pictureBox8))
                return true;

            return false;
        }


        private bool _IsSameImageInPictureBoxesHorizontally()
        {
            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox3, pictureBox6))
                return true;

            if (_IsSameImageInPictureBoxes(pictureBox1, pictureBox4, pictureBox7))
                return true;

            if (_IsSameImageInPictureBoxes(pictureBox2, pictureBox5, pictureBox8))
                return true;

            return false;
        }

        private bool _IsSameImageInPictureBoxesDiagonally()
        {
            if (_IsSameImageInPictureBoxes(pictureBox0, pictureBox4, pictureBox8))
                return true;

            if (_IsSameImageInPictureBoxes(pictureBox2, pictureBox4, pictureBox6))
                return true;


            return false;
        }

        private bool _AreAllCellsSelected()
        {


            for (byte i = 0; i < Cells.Count; i++) 
            {
                if (Cells[i].IsSelected == false)
                    return false;
            }

            return true;
        }

        private enGameStatus _ChekGameStatus()
        {
            if (_IsSameImageInPictureBoxesVertically())
                return enGameStatus.Win;

            if (_IsSameImageInPictureBoxesHorizontally())
                return enGameStatus.Win;

            if(_IsSameImageInPictureBoxesDiagonally())
                return enGameStatus.Win;

            if (!_AreAllCellsSelected())
                return enGameStatus.InProgress;

            return enGameStatus.Draw;

        }
        private void _RestartlblWinnerName()
        {
            lblWinnerName.Text = "Winner Name";
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            _RestartGame();
        }
    }

}
