using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace Calculate_Age
{
    public partial class Form1 : Form
    {
        class clsFullAge
        {
            private int _Years;
            private int _Months;
            private int _Days;

            private void _SetZeroToAllDataMembers()
            {
                _Years = 0;
                _Months = 0;
                _Days = 0;
            }
            public int Years
            {
                set
                {
                    if (value < 0 || value == 9999) 
                    {
                        _SetZeroToAllDataMembers();
                    }
                    else
                    {
                        _Years = value;
                    }
                }
                get
                {
                    return _Years;
                }
            }
            public int Month
            {
                set
                {
                    if (value < 0)
                    {
                        _SetZeroToAllDataMembers();
                    }
                    else
                    {
                        _Months = value;
                    }
                }
                get
                {
                    return _Months;
                }
            }
            public int Days
            {
                set
                {
                    if (value < 0)
                    {
                        _SetZeroToAllDataMembers();
                    }
                    else
                    {
                        _Days = value;
                    }
                }
                get
                {
                    return _Days;
                }
            }

            public clsFullAge()
            {
                _SetZeroToAllDataMembers();
            }

            public clsFullAge(int Days, int Months, int Years)
            {
                this.Years = Years;
                this.Month = Months;
                this.Days = Days;
            }

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0)
            {
                textBox2.Enabled = false;
                textBox3.Enabled = false;
            }
            else
                textBox2.Enabled = true;


        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if(textBox2.Text.Length == 0)
                textBox3.Enabled = false;
            else
                textBox3.Enabled = true; 
        }
        private bool _IsValidDate(string DateAsString, out DateTime Date)
        {
            return (DateTime.TryParse(DateAsString, out Date));
        }
        private void _ShoweLabel(Label CurrentLabel)
        {
            CurrentLabel.Visible = true;
        }
        private void _ChangeLabelColor(Label CurrentLabel, Color CurrentColor)
        {
            CurrentLabel.ForeColor = CurrentColor;
        }
        private void _ChangeLabelText(Label CurrentLabel, string CurrentText = "")
        {
            CurrentLabel.Text = CurrentText;
        }
        private void _ShowMessageError(string Message = "")
        {
            _ChangeLabelText(label4, Message);
            _ChangeLabelColor(label4, Color.Red);
            _ShoweLabel(label4);
        }
        private void _HideLabel(Label CurrentLabel)
        {
            CurrentLabel.Visible = false;
        }

        private void _HideMessageError()
        {
            _ChangeLabelText(label4,"");
            _ChangeLabelColor(label4, Color.Black);
            _HideLabel(label4);
        }


        bool _IsReachedMaxDate(DateTime Date)
        {
            return (Date.Year == 9999 && Date.Month == 12 && Date.Day == 31);
        }
        bool _IsReachedMaxYear(int Year)
        {
            return (Year == 9999);
        }
        bool _IsReachedMaxYear(int Year, int Month)
        {
            return (_IsReachedMaxYear(Year) && Month == 12);
        }


        private clsFullAge _CalculateAge(DateTime DateOfBirth)
        {
            DateTime NowDate = DateTime.Now;
            int Years = 0;
            int Months = 0;
            int Days = 0;


            if(_IsReachedMaxDate(DateOfBirth))
                return new clsFullAge(); 

            while (!_IsReachedMaxYear(DateOfBirth.Year) && DateOfBirth.AddYears(1) <= NowDate)  
            {
                DateOfBirth = DateOfBirth.AddYears(1);
                Years++;
            }

            while (!_IsReachedMaxYear(DateOfBirth.Year,DateOfBirth.Month) && DateOfBirth.AddMonths(1) <= NowDate)
            {
                DateOfBirth = DateOfBirth.AddMonths(1);
                Months++;
            }

            while (!_IsReachedMaxDate(DateOfBirth) && DateOfBirth.AddDays(1) <= NowDate)
            {
                DateOfBirth = DateOfBirth.AddDays(1);
                Days++;
            }

            return new clsFullAge(Days, Months, Years);

        }
        private string _ConvertFullAgeAsString( clsFullAge FullAge)
        {

            return FullAge.Years.ToString() +
                   " Years And, "  + 
                   FullAge.Month.ToString() + 
                   "Months And, " + 
                   FullAge.Days.ToString() + 
                   "Days.";
        }
        private void _ShowFullAgeMessage(string FullAgeAsString)
        {
            label5.Text = FullAgeAsString;
            label5.ForeColor = Color.Green;
            label5.Visible = true;
        }
        private void _HideFullAgeMessage()
        {
            label5.Text = "";
            label5.ForeColor = Color.Black;
            label5.Visible = false;
        }

        private string _GetTextBoxesAsString()
        {
            return textBox2.Text + "/" + textBox1.Text + "/" + textBox3.Text;
        }

        private string _GetDateAsString()
        {
            return _GetTextBoxesAsString();
        }
        private string _GetFullAgeAsString(DateTime DateOfBirth)
        {
            return _ConvertFullAgeAsString(_CalculateAge(DateOfBirth));
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string DateAsString = _GetDateAsString();
            string FullAgeAsString;
            DateTime DateOfBirth;

            //NotValidDate.
            if (!_IsValidDate(DateAsString, out DateOfBirth))
            {
                _HideFullAgeMessage();
                _ShowMessageError("Sorry InValid Date Try Again");
                return;
            }
            
            // The date of Bith is Biger Then the now date.
            if(DateOfBirth > DateTime.Now)
            {
                _HideFullAgeMessage();
                _ShowMessageError("Sorry Your Date Of Birth Is Biger Then The Now Date Try Again.");
                return;
            }


             _HideMessageError();
             FullAgeAsString= _GetFullAgeAsString(DateOfBirth);
             _ShowFullAgeMessage(FullAgeAsString);


        }
    }
}
