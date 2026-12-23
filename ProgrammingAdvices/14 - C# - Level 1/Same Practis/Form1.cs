using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Same_Practis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void UpLabelByXPositions(Label CurrentLabel,int NumberOfPositions)
        {
            CurrentLabel.Location = new Point(CurrentLabel.Location.X, CurrentLabel.Location.Y + NumberOfPositions);
        }

        private void DownLabelByXPositions(Label CurrentLabel, int NumberOfPositions)
        {
            UpLabelByXPositions(CurrentLabel, NumberOfPositions);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            UpLabelByXPositions(label1, -4);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DownLabelByXPositions(label1, 4);
        }

        private void GoLabelToRightByXPositions(Label CurrentLabel, int NumberOfPositions)
        {
            CurrentLabel.Location = new Point(CurrentLabel.Location.X + NumberOfPositions, CurrentLabel.Location.Y);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            GoLabelToRightByXPositions(label1, 4);
        }

        private void GoLabelToLeftByXPositions(Label CurrentLabel, int NumberOfPositions)
        {
            GoLabelToRightByXPositions(label1, NumberOfPositions);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            GoLabelToLeftByXPositions(label1, -4);
        }

        private void IncrsLabelFont(Label CurrentLabel, sbyte NumberOfAdd)
        {
            CurrentLabel.Font = new Font(CurrentLabel.Font.Name, CurrentLabel.Font.Size + NumberOfAdd, CurrentLabel.Font.Style);
        }

        private void DecrsLabelFont(Label CurrentLabel, sbyte NumberOfAdd)
        {
            IncrsLabelFont(CurrentLabel, NumberOfAdd);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            DecrsLabelFont(label1, -1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            IncrsLabelFont(label1, 1);
        }
    }
}
