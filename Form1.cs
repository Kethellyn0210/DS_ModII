using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_calculadora
{
    public partial class FrmCalculadora : Form
    {
        public FrmCalculadora()
        {
            InitializeComponent();
            cmbTipo.Items.Add("Converções Númericas");

        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbTipo.SelectedIndex)
            {
                case 0:
                    grpBasica.Enabled = true;
                    grpExtras.Enabled = false;
                    break;
                    case 1: 
                        grpBasica.Enabled = false;
                        grpExtras.Enabled = true;
                    break;
                    case 2: 
                        break;
            }
        }

        private void Verificacao_Operacao(object sender, EventArgs e)
        {
            double valor1, valor2;
            if (txtNum1.Text != "" && txtNum2.Text != "")
            {
                valor1 = double.Parse(txtNum1.Text);
                valor2 = double.Parse(txtNum2.Text);

                switch ((sender as RadioButton).Text)
                {
                    case "&Adição":
                        txtResultado.Text = (valor1 + valor2).ToString();
                        picImagem.Image = Properties.Resources.soma;
                        break;
                    case "&Subtração":
                        txtResultado.Text = (valor1 - valor2).ToString();
                        picImagem.Image = Properties.Resources.sub;
                        break;
                    case "&Multiplicação":
                        txtResultado.Text = (valor1 * valor2).ToString();
                        picImagem.Image = Properties.Resources.multi;
                        break;
                    default:
                        txtResultado.Text = (valor1 / valor2).ToString();
                        picImagem.Image = Properties.Resources.div;
                        break;
                }
            }
            else {
                MessageBox.Show("É necessário informar " +
                    "primeiro os valores para cálculo e depois " +
                    "escolher a opção do Cálculo", "Consistência");
                 }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            foreach (var item in grpBasica.Controls)
            {
                if (item is TextBox)
                {
                    (item as TextBox).Clear();
                }
                else if (item is PictureBox)
                {
                    (item as PictureBox).Image = null;
                }
                else if (item is GroupBox)
                {
                    foreach (Control item2 in (item as GroupBox).Controls)
                    {
                        (item2 as RadioButton).Checked = false;
                    }
                }
            }
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpBasica_Enter(object sender, EventArgs e)
        {

        }

        private void FrmCalculadora_Load(object sender, EventArgs e)
        {

        }

       

        private void CalculoOperacao(object sender, EventArgs e)
        {//inicio
            if (txtNumo1.Text != "" && txtNumo2.Text != "")
            {
            switch ((sender as RadioButton).Tag)
            {
                case "1":
                    txtResult2.Text = Math.Sqrt(Convert.ToDouble(txtNumo1.Text)).ToString();
                    picImagem2.Image = Projeto_calculadora.Properties.Resources.Raiz;
                    break;
                 case "2":
                     txtResult2.Text = Math.Pow(Convert.ToDouble(txtNumo1.Text),
                         Convert.ToDouble(txtNumo2.Text)).ToString();
                picImagem2.Image = Projeto_calculadora.Properties.Resources.expon;
                    break;
                case "3":
                    txtResult2.Text = (Convert.ToDouble(txtNumo1.Text)
                        *Convert.ToDouble(txtNumo2.Text) / 100).ToString();
                    picImagem2.Image = Projeto_calculadora.Properties.Resources.Por;
                break;
                case "4":
                    txtResult2.Text = (Convert.ToDouble(txtNumo1.Text) %
                        Convert.ToDouble(txtNumo2.Text)).ToString();
                    picImagem2.Image = Projeto_calculadora.Properties.Resources.mod;
                    break;
            }
            }
            else
            {
                MessageBox.Show("É necessário informar " +
                    "primeiro os valores para cálculo e depois " +
                    "escolher a opção do Cálculo", "Consistência");
                txtNum1.Focus();
            }
        }//fim

        

        private void btnLimpar2_Click(object sender, EventArgs e)
        {
            foreach (var item in grpExtras.Controls)
            {
                if (item is TextBox)
                {
                    (item as TextBox).Clear();
                }
                else if (item is PictureBox)
                {
                    (item as PictureBox).Image = null;
                }
                else if (item is GroupBox)
                {
                    foreach (Control item2 in (item as GroupBox).Controls)
                    {
                        (item2 as RadioButton).Checked = false;
                    }
                }
            }
        }
        private void btnFechar2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

