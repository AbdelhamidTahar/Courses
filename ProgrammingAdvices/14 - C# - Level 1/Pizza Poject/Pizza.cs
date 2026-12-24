using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Poject
{
    public partial class Pizza : Form
    {
        public Pizza()
        {
            InitializeComponent();
            lblTotalPriceContant.Text="$"+ _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();
        }

        private float _CalculateSizeChoicePrice()
        {

            if (rdbSmallChoise.Checked == true)
                return float.Parse(rdbSmallChoise.Tag.ToString());

            if (rdbMeduimChoise.Checked == true)
                return float.Parse(rdbMeduimChoise.Tag.ToString());

            if (rdbLargChoise.Checked == true)
                return float.Parse(rdbLargChoise.Tag.ToString());
            

            return 0;
        }

        private float _CalculatCrustTypePrice()
        {

            if (rdbThinkCrusts.Checked == true)
                return float.Parse(rdbThinkCrusts.Tag.ToString());

            if (rdbThinCrust.Checked == true)
                return float.Parse(rdbThinCrust.Tag.ToString());


            return 0;
        }

        private float _CalculatToppingsPrice()
        {
            float ToppingsPrice = 0;

            if (chkExtraCheesChoice.Checked == true)
                ToppingsPrice +=float.Parse(chkExtraCheesChoice.Tag.ToString());

            if (chkGreenPeppersChoice.Checked == true)
                ToppingsPrice += float.Parse(chkGreenPeppersChoice.Tag.ToString());

            if (chkMushroomsChoice.Checked == true)
                ToppingsPrice += float.Parse(chkMushroomsChoice.Tag.ToString());

            if (chkOlivesChoice.Checked == true)
                ToppingsPrice += float.Parse(chkOlivesChoice.Tag.ToString());

            if (chkOnionChoice.Checked == true)
                ToppingsPrice += float.Parse(chkOnionChoice.Tag.ToString());

            if (chkTomatoesChoice.Checked == true)
                ToppingsPrice += float.Parse(chkTomatoesChoice.Tag.ToString());

            return ToppingsPrice;
        }

        private float _CalculateTotalPrice()
        {
            float TotalPrice = 0;

            TotalPrice += _CalculateSizeChoicePrice();
            TotalPrice += _CalculatCrustTypePrice();
            TotalPrice += _CalculatToppingsPrice();

            return TotalPrice;
        }

        private void rdbSmallChoise_CheckedChanged(object sender, EventArgs e)
        {
            lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }

        private void rdbMeduimChoise_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }

        private void rdbLargChoise_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }

        private void rdbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }

        private void rdbThinkCrusts_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }

        private void chkExtraCheesChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void chkMushroomsChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void chkTomatoesChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void chkOnionChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void chkOlivesChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void chkGreenPeppersChoice_CheckedChanged(object sender, EventArgs e)
        {
            lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
            lblToppingsContant.Text = _GetToppings();

        }

        private void rdbEatInChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();

        }

        private void rdbEatOutChoice_CheckedChanged(object sender, EventArgs e)
        {
                lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();

        }

        private string _ConverstListToppingsToString(List<string> lstToppings)
        {
            if (lstToppings.Count == 0) 
                return "No Toppings.";

            string Toppings = "";
            int Count = lstToppings.Count-1;

            //Last Item Not Selected.
            for (int i = 0; i < Count; i++)
            { 
                Toppings += lstToppings[i] + ", ";
                if (i == 2)
                    Toppings += "\n";
            }

            //Last Item
            Toppings += lstToppings[Count] + ".";


            return Toppings;
        }
        private bool IsToppingSelecte(CheckBox chkTopping)
        {
            return (chkTopping.Checked);
        }
        private string _GetToppings()
        {
            List<string> lstToppings = new List<string>();

            if (IsToppingSelecte(chkExtraCheesChoice))
                lstToppings.Add(chkExtraCheesChoice.Text);

            if (IsToppingSelecte(chkGreenPeppersChoice))
                lstToppings.Add(chkGreenPeppersChoice.Text);

            if (IsToppingSelecte(chkMushroomsChoice))
                lstToppings.Add(chkMushroomsChoice.Text);

            if (IsToppingSelecte(chkOlivesChoice))
                lstToppings.Add(chkOlivesChoice.Text);

            if (IsToppingSelecte(chkOnionChoice))
                lstToppings.Add(chkOnionChoice.Text);

            if (IsToppingSelecte(chkTomatoesChoice))
                lstToppings.Add(chkTomatoesChoice.Text);

            return _ConverstListToppingsToString(lstToppings);
        }
    }
}
