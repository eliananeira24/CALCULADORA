using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULADORA.FONT
{
    public partial class calculadora : Form
    {
        double primernumero = 0;
          double segundonumero = 0;
          double resultado = 0;
        string operacion;
        public calculadora()
        {
            InitializeComponent();
        }

        private void barracalc_TextChanged(object sender, EventArgs e)
        {

        }

        private void NUMERO1_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "1";
            
        }

        private void NUMERO2_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "2";
        }

        private void NUMERO3_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "3";
        }

        private void NUMERO4_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "4";
        }

        private void NUMERO5_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "5";
        }

        private void NUMERO6_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "6";
        }

        private void NUMERO7_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "7";
        }

        private void NUMERO8_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "8";
        }

        private void NUMERO9_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "9";
        }

        private void NUMERO0_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + "0";
            
        }

        private void SUMA_Click(object sender, EventArgs e)
        { 
            operacion = "+";
            primernumero = double.Parse(barracalc.Text);
            barracalc.Clear();

        }

        private void RESTA_Click(object sender, EventArgs e)
        {
            operacion = "-";
            primernumero = double.Parse(barracalc.Text);
            barracalc.Clear();
        }

        private void MULT_Click(object sender, EventArgs e)
        {
            operacion = "*";
            primernumero = double.Parse(barracalc.Text);
            barracalc.Clear();
        }

        private void DIV_Click(object sender, EventArgs e)
        {
            operacion = "/";
            primernumero = double.Parse(barracalc.Text);
            barracalc.Clear();
        }

        private void PORCTJ_Click(object sender, EventArgs e)
        {
            operacion = "%";
            primernumero = double.Parse(barracalc.Text);
            barracalc.Clear();
        }

        private void result_Click(object sender, EventArgs e)
        {
            segundonumero= double.Parse(barracalc.Text);
            if (operacion== "+")
                {
                 resultado = primernumero + segundonumero;
                barracalc.Text = resultado.ToString();
                }
            else if (operacion == "-")
            {
                resultado = primernumero - segundonumero;
                barracalc.Text = resultado.ToString();

            }
            else if (operacion == "/")
            {
                resultado = primernumero / segundonumero;
                barracalc.Text = resultado.ToString();
            }
            else if (operacion  == "%")
            {
                resultado = (primernumero % segundonumero);
                barracalc.Text = resultado.ToString();
            }
            
                    
           




                while (operacion == "*")
                {
                    resultado = primernumero * segundonumero;
                    barracalc.Text = resultado.ToString();
                    break;

                } 
        }

        private void BORRAR_Click(object sender, EventArgs e)
        {
            resultado = 0;
            operacion = "";
            barracalc.Clear();
        }
        
        private void COMA_Click(object sender, EventArgs e)
        {
            barracalc.Text = barracalc.Text + ",";
        }
    }
}
