using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L_Italiano_Pizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            else if (rbMedium.Checked)
                return Convert.ToSingle(rbMedium.Tag);
            else
                return Convert.ToSingle(rbLarge.Tag);
        }

        float GetSelectedCrustPrice()
        {
            if(rbThin.Checked)
                return Convert.ToSingle(rbThin.Tag);
            else
                return Convert.ToSingle(rbThick.Tag);
        }

        float CalculateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chkExtraCheese.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkExtraCheese.Tag);
            if (chkOnion.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOnion.Tag);
            if (chkMushrooms.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);
            if (chkOlives.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOlives.Tag);
            if (chkTomatoes.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkTomatoes.Tag);
            if (chkGreenPeppers.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkGreenPeppers.Tag);

            return ToppingsTotalPrice;
        }

        int HowManyPizza()
        {
            return Convert.ToInt32(nudNumberOfPizza.Value);
        }

        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice() + GetSelectedCrustPrice() + CalculateToppingsPrice()) * HowManyPizza();
        }

        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            
            if(rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }
            if(rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }
            if(rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if(rbThin.Checked)
            {
                lblCrust.Text = "Thin Crust";
                return;
            }
            if(rbThick.Checked)
            {
                lblCrust.Text = "Thick Crust";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice() ;
            string sToppings = "";

            if (chkExtraCheese.Checked)
                sToppings = "Extra Cheese";
            if (chkOnion.Checked)
                sToppings += ", Onion";
            if (chkMushrooms.Checked)
                sToppings += ", Mushrooms";
            if (chkOlives.Checked)
                sToppings += ", Olives";
            if (chkTomatoes.Checked)
                sToppings += ", Tomatoes";
            if (chkGreenPeppers.Checked)
                sToppings += ", Green Peppers";

            if(sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length-1).Trim();
            }

            if (sToppings == "")
                sToppings = "No Toppings";

            lblToppings.Text = sToppings;
        }

        void UpdateWhereToEat()
        {
            if(rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In";
                return;
            }
            if(rbTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out";
                return;
            }
        }

        void UpdateHowManyPizza()
        {
            UpdateTotalPrice();

            lblNumericUpDown.Text = HowManyPizza().ToString();
        }

        void UpdateOrderSummary()
        {
            UpdateSize() ;
            UpdateToppings() ;
            UpdateCrust() ;
            UpdateWhereToEat();
            UpdateHowManyPizza();
            UpdateTotalPrice() ;
        }

        void ResetForm()
        {
            btnOrderPizza.Enabled = true;
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrust.Enabled = true;
            gbWhereToEat.Enabled = true;

            rbMedium.Checked = true;

            chkExtraCheese.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPeppers.Checked = false;

            rbThin.Checked = true;

            rbEatIn.Checked = true;

            nudNumberOfPizza.Value = 1;
            gbNumberOfPizza.Enabled = true;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrust.Enabled = false;
                gbWhereToEat.Enabled = false;
                gbNumberOfPizza.Enabled = false;
            }
            else
            {
                MessageBox.Show("Update your order", "Update", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
           ResetForm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void nudNumberOfPizza_ValueChanged(object sender, EventArgs e)
        {
            UpdateHowManyPizza();
        }
    }
}
