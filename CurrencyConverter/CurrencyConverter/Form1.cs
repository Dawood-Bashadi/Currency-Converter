using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            this.FromBox.SelectedIndexChanged += new System.EventHandler(this.FromBox_SelectedIndexChanged);
            this.ToBox.SelectedIndexChanged += new System.EventHandler(this.ToBox_SelectedIndexChanged);

        }

        private void AmountBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
            {
                e.Handled = true;
            }

            
            if (e.KeyChar == 46 && AmountBox.Text.Contains("."))
            {
                e.Handled = true; 
            }

        }

        private void Convertbtn_Click(object sender, EventArgs e)
        {
            

            double amount = 0;


            Massage.Text = "";

            if (double.TryParse(AmountBox.Text, out amount))
            {
              

                if (FromBox.SelectedItem == null || ToBox.SelectedItem == null)
                {
                    Massage.Text = "Please chose both currencies";
                    return;
                }


                string fromCurrency = FromBox.SelectedItem.ToString();
                string toCurrency = ToBox.SelectedItem.ToString();

                double result = ConvertCurrency(amount, fromCurrency, toCurrency);

                ResultVal.Text = $"{result} {toCurrency}";
            }

      
            else
            {
               Massage.Text = "Please enter a value";
            }
        }

        private double ConvertCurrency(double amount, string fromCurrency, string toCurrency)
        {
           
            double rate = 0;

  
            if (fromCurrency == "SAR" && toCurrency == "USD")
                rate = 0.27;

            else if (fromCurrency == "SAR" && toCurrency == "EUR")
                rate = 0.23; 

            else if (fromCurrency == "USD" && toCurrency == "SAR")
                rate = 3.75; 

            else if (fromCurrency == "USD" && toCurrency == "EUR")
                rate = 0.85; 

            else if (fromCurrency == "EUR" && toCurrency == "SAR")
                rate = 4.35; 

            else if (fromCurrency == "EUR" && toCurrency == "USD")
                rate = 1.18; 

            
            return amount * rate;

        }

        private void AmountBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Convertbtn.Focus();
                Convertbtn.PerformClick();
            }
        }


        private void UpdateFlag(string currencyCode, PictureBox flagBox)
        {
            switch (currencyCode)
            {
                case "USD":
                    flagBox.Image = Properties.Resources.USD;
                    break;
                case "SAR":
                    flagBox.Image = Properties.Resources.SAR;
                    break;
                case "EUR":
                    flagBox.Image = Properties.Resources.EUR;
                    break;
                default:
                    flagBox.Image = null;
                    break;
            }
        }


        private void FromBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FromBox.SelectedItem != null)
                UpdateFlag(FromBox.SelectedItem.ToString(), FromFlag);
        }

        private void ToBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ToBox.SelectedItem != null)
                UpdateFlag(ToBox.SelectedItem.ToString(), ToFlag);
        }

    }
 }
