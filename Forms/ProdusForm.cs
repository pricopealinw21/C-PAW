using LivrariDomiciliu.Models;
using System;
using System.Windows.Forms;

namespace LivrariDomiciliu.Forms
{
    public partial class ProdusForm : Form
    {
        private ProduseComanda produs;

        public ProdusForm()
        {
            InitializeComponent();
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                produs = new ProduseComanda(
                    0,
                    txtNumeProdus.Text.Trim(),
                    decimal.Parse(txtPret.Text),
                    int.Parse(txtCantitate.Text),
                    txtDescriere.Text.Trim()
                );

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNumeProdus.Text))
            {
                MessageBox.Show("Vă rugăm introduceți numele produsului!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumeProdus.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPret.Text, out decimal pret) || pret <= 0)
            {
                MessageBox.Show("Vă rugăm introduceți un preț valid!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPret.Focus();
                return false;
            }

            if (!int.TryParse(txtCantitate.Text, out int cantitate) || cantitate <= 0)
            {
                MessageBox.Show("Vă rugăm introduceți o cantitate validă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCantitate.Focus();
                return false;
            }

            return true;
        }

        public ProduseComanda GetProdus()
        {
            return produs;
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
