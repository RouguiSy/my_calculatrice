using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace frmCalculatrice
{
    public partial class frmCalculatrice : Form
    {
        Double valeur = 0;
        String operation = "";
        bool operation_pressed = false;
        public frmCalculatrice()
        {
            InitializeComponent();
            // Affiche le séparateur décimal local (',' en fr-FR)
            btnV.Text = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void btn1X_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void btn1_click(object sender, EventArgs e)
        {
            if (( txtResultats.Text == "0" ) || (operation_pressed))
                txtResultats.Clear();

            operation_pressed = false;
            Button button = (Button)sender;
            if (button.Text == ",")
            {
                if (!txtResultats.Text.Contains(","))
                    txtResultats.Text = txtResultats.Text + button.Text;

            }else
                txtResultats.Text = txtResultats.Text + button.Text;
        }

        private void txtResultats_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void operator_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (valeur != 0)
            {
                btnE.PerformClick();
                operation = button.Text;
                label1.Text = valeur + " " + operation;
                operation_pressed = true;
            }
            else {

                operation = button.Text;
                if (!double.TryParse(txtResultats.Text,
                                     NumberStyles.Float | NumberStyles.AllowThousands,
                                     CultureInfo.CurrentCulture,
                                     out valeur))
                {
                    // gestion propre : remettre 0 ou afficher message
                    valeur = 0;
                    txtResultats.Text = "0";
                }
                label1.Text = valeur + " " + operation;
                operation_pressed = true;
            }
        }

        private void btnce_click(object sender, EventArgs e)
        {
            txtResultats.Text = "0";
        }

        private void btnc_click(object sender, EventArgs e)
        {
            txtResultats.Text = "0";
            valeur = 0;
        }

        private void btne_click(object sender, EventArgs e)
        {
            switch(operation)
            {
                case "+":
                    txtResultats.Text = (valeur + Double.Parse(txtResultats.Text)).ToString();
                    break;
                case "-":
                    txtResultats.Text = (valeur - Double.Parse(txtResultats.Text)).ToString();
                    break;
                case "*":
                    txtResultats.Text = (valeur * Double.Parse(txtResultats.Text)).ToString();
                    break;
                case "/":
                    txtResultats.Text = (valeur / Double.Parse(txtResultats.Text)).ToString();
                    break;
                default:
                    break;
            }
            valeur = Double.Parse(txtResultats.Text);
            label1.Text = "";
        }
    }
}
