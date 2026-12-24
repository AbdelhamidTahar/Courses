using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Pizza_Poject
{
    public partial class Pizza : Form
    {
        public Pizza()
        {
            InitializeComponent();
            lblTotalPriceContant.Text="$"+ _CalculateTotalPrice().ToString();
           // lblToppingsContant.Text = _GetToppings();
        }

        private float _CalculateSizeChoicePrice()
        {

            if (rdbSmallChoise.Checked == true)
                return Convert.ToSingle(rdbSmallChoise.Tag);
           
            if (rdbMeduimChoise.Checked == true)
                return Convert.ToSingle(rdbMeduimChoise.Tag);

            if (rdbLargChoise.Checked == true)
                return Convert.ToSingle(rdbLargChoise.Tag);
            

            return 0;
        }

        private float _CalculatCrustTypePrice()
        {

            if (rdbThinkCrusts.Checked == true)
                return Convert.ToSingle(rdbThinkCrusts.Tag);

            if (rdbThinCrust.Checked == true)
                return Convert.ToSingle(rdbThinCrust.Tag);


            return 0;
        }

        private float _CalculatToppingsPrice()
        {
            float ToppingsPrice = 0;

            if (chkExtraCheesChoice.Checked == true)
                ToppingsPrice +=Convert.ToSingle(chkExtraCheesChoice.Tag);

            if (chkGreenPeppersChoice.Checked == true)
                ToppingsPrice += Convert.ToSingle(chkGreenPeppersChoice.Tag);

            if (chkMushroomsChoice.Checked == true)
                ToppingsPrice += Convert.ToSingle(chkMushroomsChoice.Tag);

            if (chkOlivesChoice.Checked == true)
                ToppingsPrice += Convert.ToSingle(chkOlivesChoice.Tag);

            if (chkOnionChoice.Checked == true)
                ToppingsPrice += Convert.ToSingle(chkOnionChoice.Tag);

            if (chkTomatoesChoice.Checked == true)
                ToppingsPrice += Convert.ToSingle(chkTomatoesChoice.Tag);

            return ToppingsPrice;
        }

        private float _CalculateTotalPrice()
        {
            return _CalculateSizeChoicePrice()+ _CalculatCrustTypePrice()+ _CalculatToppingsPrice();
        }

        private void UpdateTotalPrice()
        {
            lblTotalPriceContant.Text = "$" + _CalculateTotalPrice().ToString();
        }
        private void UpdateSize()
        {
            UpdateTotalPrice();

            if(rdbSmallChoise.Checked)
            {
                lblSizeContant.Text = "Small";
                return;
            }

            if (rdbMeduimChoise.Checked)
            {
                lblSizeContant.Text = "Meduim";
                return;
            }

            if (rdbLargChoise.Checked)
            {
                lblSizeContant.Text = "Larg";
                return;
            }
        }
        private void rdbSmallChoise_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdbMeduimChoise_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdbLargChoise_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rdbThinCrust.Checked)
            { 
                lblCrustContant.Text = "Thin Crust";
                return;
            }

            if(rdbThinkCrusts.Checked)
            {
                lblCrustContant.Text = "Think Crust";
                return;
            }


        }
        private void rdbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdbThinkCrusts_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void UpdateToppings()
        {
            UpdateTotalPrice();

            string Toppings = "";

            if (chkExtraCheesChoice.Checked)
                Toppings += chkExtraCheesChoice.Text;

            if (chkGreenPeppersChoice.Checked)
                Toppings +=", " + chkGreenPeppersChoice.Text;

            if (chkMushroomsChoice.Checked)
                Toppings += ", " + chkMushroomsChoice.Text;

            if (chkOlivesChoice.Checked)
                Toppings += ", " + chkOlivesChoice.Text;

            if (chkOnionChoice.Checked)
                Toppings += ", " + chkOnionChoice.Text;

            if (chkTomatoesChoice.Checked)
                Toppings += ", " + chkTomatoesChoice.Text;

            if (Toppings.StartsWith(","))
                Toppings = Toppings.Substring(1, Toppings.Length - 1);
            Toppings.Trim();

            if (Toppings == "") 
                Toppings = "No Topping.";

            lblToppingsContant.Text = Toppings;
        }

        private void chkExtraCheesChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushroomsChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoesChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnionChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlivesChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppersChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void UpdateWhereToEat()
        {
            UpdateTotalPrice();

            if (rdbEatInChoice.Checked)
            {lblWhereToEat.Text= rdbEatInChoice.Text;
                return;
            }

            if (rdbEatOutChoice.Checked)
            {
                lblWhereToEat.Text = rdbEatOutChoice.Text;
                return;
            }
        }
        private void rdbEatInChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rdbEatOutChoice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }
        private void _DesibleEatChoice()
        {
            grbWhereToEat.Enabled=false;
        }
        private void _DesibleSizePizzaChoice()
        {
            grbSizeChoice.Enabled=false;
        }
        private void _DesibleCrustPizzaChoice()
        {
            grbCrustType.Enabled=false;
        }
        private void _DesibleToppingsPizzaChoice()
        {
            grbToppings.Enabled=false;
        }
        private void _DesibledAllChoiceControls()
        {
            _DesibleEatChoice();
            _DesibleSizePizzaChoice();
            _DesibleCrustPizzaChoice();
            _DesibleToppingsPizzaChoice();
        }
        private void _DesibledAllChoice()
        {
            _DesibledAllChoiceControls();
        }


        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                if (MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    _DesibledAllChoice();
        }

        private void _ResetSizePizzaChoice()
        {
            grbSizeChoice.Enabled = true;
            rdbLargChoise.Checked = true;
        }
        private void _ResetCrustPizzaChoice()
        {
            grbCrustType.Enabled = true;
            rdbThinCrust.Checked = true;

        }
        private void _ResetEatPizzaPlaceChoice()
        {
            grbWhereToEat.Enabled = true;
            rdbEatInChoice.Checked = true;
        }
        private void _ResetToppingsPizzaChoice()
        {
            grbToppings.Enabled = true;
            chkExtraCheesChoice.Checked = false;
            chkGreenPeppersChoice.Checked = false;
            chkMushroomsChoice.Checked = false;
            chkOlivesChoice.Checked = false;
            chkOnionChoice.Checked = false;
            chkTomatoesChoice.Checked = false;
        }

        private void ResetForm()
        {
            _ResetSizePizzaChoice();
            _ResetCrustPizzaChoice();
            _ResetEatPizzaPlaceChoice();
            _ResetToppingsPizzaChoice();
        }

        void UpdateOrderSummary()
        {

            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ResetForm();

        }
    }
}
