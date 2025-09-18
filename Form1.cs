using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            if(rbSmall.Checked==true)
                    {
                lbSize.Text = "Small";
                }
            CalculateTotalPrice();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMeduim.Checked == true)
            {
                lbSize.Text = "Meduim";
            }
            CalculateTotalPrice();

        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLarg.Checked == true)
            {
                lbSize.Text = "Large";
            }
            CalculateTotalPrice();

        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            if(rbThin.Checked == true)
            {
                lbCrust.Text = "Thin Crust";
            }
            CalculateTotalPrice();

        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            if(rbThick.Checked == true)
            {
                lbCrust.Text = "Thick Crust";
            }
            CalculateTotalPrice();

        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if(rbEatIn.Checked == true)
            {
                lbWhereToEat.Text = "Eat In";
            }
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if(rbTakeOut.Checked == true)
            {
                lbWhereToEat.Text = "Take Out";
            }
        }
        private void GetToppingsThatChecked()
        {
            string TotalToppings = "";
            if(ChkExtraChees.Checked == true)
            {
                TotalToppings += " Extra Chees ";
            }
            if(ChkMushrooms.Checked == true)
            {
                TotalToppings += " Mushrooms ";
            }
            if(ChkTomatoes.Checked == true)
            {
                TotalToppings += " Tomatoes ";
            }
            if(ChkOlives.Checked == true)
            {
                TotalToppings += " Olives ";

            }
            if(ChkGreenPaper.Checked==true)
            {
                TotalToppings += " Green Paper ";

            }
            if(ChkOnions.Checked==true)
            {
                TotalToppings += " Onions ";

            }
            TxtToppings.Text= TotalToppings;
        }

        private void GetSaucesThatChecked()
        {
            string Sauces = "";
            if (ChkMayo.Checked == true)
            {
                Sauces += " Mayonnaise ";
            }
            if(ChkKetchup.Checked == true)
            {
                Sauces += " Ketchup ";
            }
            if(ChkBBQ.Checked==true)
            {
                Sauces += " BBQ ";
            }
            TxtSauces.Text= Sauces;
        }
        private void ChkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();

        }

        private void ChkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();


        }

        private void ChkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();


        }

        private void ChkOnions_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();


        }

        private void ChkOlives_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();


        }

        private void ChkGreenPaper_CheckedChanged(object sender, EventArgs e)
        {
            GetToppingsThatChecked();
            CalculateTotalPrice();


        }

        private void ChkMayo_CheckedChanged(object sender, EventArgs e)
        {
            GetSaucesThatChecked();
            CalculateTotalPrice();

        }

        private void ChkKetchup_CheckedChanged(object sender, EventArgs e)
        {
            GetSaucesThatChecked();
            CalculateTotalPrice();


        }

        private void ChkBBQ_CheckedChanged(object sender, EventArgs e)
        {
            GetSaucesThatChecked();
            CalculateTotalPrice();


        }
        private float CalculateSizePrice()
        {
            float SizePrice = 0;
            if(rbSmall.Checked)
            {
                SizePrice = Convert.ToSingle( rbSmall.Tag);
            }
            if (rbMeduim.Checked)
            {
                SizePrice = Convert.ToSingle(rbMeduim.Tag);

            }
            if (rbLarg.Checked)
            {
                SizePrice = Convert.ToSingle(rbLarg.Tag);

            }
            return SizePrice;

        }

        private float CalculateToppingsPrice()
        {
            float ToppingsPrice = 0;
            if (ChkExtraChees.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle( ChkExtraChees.Tag);
            }
            if (ChkMushrooms.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle(ChkMushrooms.Tag);

            }
            if (ChkTomatoes.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle(ChkTomatoes.Tag);

            }
            if (ChkOlives.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle(ChkOlives.Tag);

            }
            if (ChkGreenPaper.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle(ChkGreenPaper.Tag);

            }
            if (ChkOnions.Checked == true)
            {
                ToppingsPrice += Convert.ToSingle(ChkOnions.Tag);

            }
            return ToppingsPrice; 
        }

        private float CalculateSaucesPrice()
        {
            float SaucesPrice = 0;
            if (ChkMayo.Checked == true)
            {
                SaucesPrice += Convert.ToSingle(ChkMayo.Tag);
            }
            if (ChkKetchup.Checked == true)
            {
                SaucesPrice += Convert.ToSingle(ChkKetchup.Tag);
            }
            if (ChkBBQ.Checked == true)
            {
                SaucesPrice += Convert.ToSingle(ChkBBQ.Tag);
            }
            return SaucesPrice;
        }

        private float CalculateCrustPrice()
        {
            float CrustPrice = 0;
            if (rbThick.Checked == true)
            {
                CrustPrice += Convert.ToSingle(rbThick.Tag);
            }
            if(rbThin.Checked == true)
            {
                CrustPrice += Convert.ToSingle(rbThin.Tag);
            }
            return CrustPrice;

         }


        private void CalculateTotalPrice()
        {
           float TotalPrice=CalculateCrustPrice()+CalculateSaucesPrice()+CalculateToppingsPrice()+CalculateSizePrice();
           lbPrice.Text=TotalPrice.ToString();

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Are You Sure Do You Want This Order?", "Confirming Order", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2)==DialogResult.OK)
                    {
                MessageBox.Show("Order Done", "Order Placed Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                groupBox1.Enabled= false;
                groupBox2.Enabled= false;
                groupBox3.Enabled= false;
                groupBox4.Enabled= false;
                groupBox5.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;
            groupBox5.Enabled = true;
                               
            rbSmall.Checked = true;
            rbTakeOut.Checked = true;
            rbThin.Checked = true;

            ChkBBQ.Checked = false;
            ChkMayo.Checked = false;
            ChkKetchup.Checked = false;


            ChkTomatoes.Checked = false;
            ChkExtraChees.Checked = false;
            ChkOnions.Checked = false;
            ChkOlives.Checked = false;
            ChkGreenPaper.Checked = false;
            ChkMushrooms.Checked = false;
            

            
        }
    }
}
