using LivrariDomiciliu.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LivrariDomiciliu.Forms
{
    public partial class ClientForm : Form
    {
        private List<Clienti> clienti;
        private Clienti clientEditat;

        public ClientForm(List<Clienti> clientiList, Clienti client = null)
        {
            InitializeComponent();
            clienti = clientiList;
            clientEditat = client;

            if (clientEditat != null)
            {
                LoadClientData();
                Text = "Editare Client";
            }
            else
            {
                Text = "Adăugare Client Nou";
            }
        }

        private void LoadClientData()
        {
            if (clientEditat != null)
            {
                txtNume.Text = clientEditat.Nume;
                txtPrenume.Text = clientEditat.Prenume;
                txtAdresa.Text = clientEditat.Adresa;
                txtTelefon.Text = clientEditat.Telefon;
                txtEmail.Text = clientEditat.Email;
            }
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (clientEditat == null)
                {
                    var newClient = new Clienti(
                        GetNextId(),
                        txtNume.Text.Trim(),
                        txtPrenume.Text.Trim(),
                        txtAdresa.Text.Trim(),
                        txtTelefon.Text.Trim(),
                        txtEmail.Text.Trim()
                    );
                    clienti.Add(newClient);
                }
                else
                {
                    clientEditat.Nume = txtNume.Text.Trim();
                    clientEditat.Prenume = txtPrenume.Text.Trim();
                    clientEditat.Adresa = txtAdresa.Text.Trim();
                    clientEditat.Telefon = txtTelefon.Text.Trim();
                    clientEditat.Email = txtEmail.Text.Trim();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Vă rugăm introduceți numele!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNume.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Vă rugăm introduceți prenumele!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrenume.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAdresa.Text))
            {
                MessageBox.Show("Vă rugăm introduceți adresa!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAdresa.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Vă rugăm introduceți telefonul!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefon.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vă rugăm introduceți email-ul!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private int GetNextId()
        {
            int maxId = 0;
            foreach (var client in clienti)
            {
                if (client.IdClient > maxId)
                    maxId = client.IdClient;
            }
            return maxId + 1;
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtNume_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
