using LivrariDomiciliu.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LivrariDomiciliu.Forms
{
    public partial class FacturaForm : Form
    {
        private List<Facturi> facturi;
        private List<Comenzi> comenzi;
        private List<Clienti> clienti;
        private Facturi facturaEditata;

        public FacturaForm(List<Facturi> facturiList, List<Comenzi> comenziList, List<Clienti> clientiList, Facturi factura = null)
        {
            InitializeComponent();
            facturi = facturiList;
            comenzi = comenziList;
            clienti = clientiList;
            facturaEditata = factura;
            
            LoadComenzi();
            LoadStatusuriPlata();
            
            if (facturaEditata != null)
            {
                LoadFacturaData();
                Text = "Editare Factură";
            }
            else
            {
                Text = "Adăugare Factură Nouă";
                dtpDataEmitere.Value = DateTime.Now;
                dtpDataScadenta.Value = DateTime.Now.AddDays(30);
            }
        }

        private void LoadComenzi()
        {
            cmbComenzi.Items.Clear();
            foreach (var comanda in comenzi)
            {
                cmbComenzi.Items.Add($"#{comanda.IdComanda} - {comanda.Client?.NumeComplet} - {comanda.ValoareTotala:C}");
            }
            
            if (cmbComenzi.Items.Count > 0)
                cmbComenzi.SelectedIndex = 0;
        }

        private void LoadStatusuriPlata()
        {
            cmbStatusPlata.Items.Clear();
            cmbStatusPlata.Items.Add("Neplatită");
            cmbStatusPlata.Items.Add("Parțial Plătită");
            cmbStatusPlata.Items.Add("Plătită");
            cmbStatusPlata.Items.Add("Restanță");
            
            if (cmbStatusPlata.Items.Count > 0)
                cmbStatusPlata.SelectedIndex = 0;
        }

        private void LoadFacturaData()
        {
            if (facturaEditata != null)
            {
                var comandaIndex = comenzi.FindIndex(c => c.IdComanda == facturaEditata.IdComanda);
                if (comandaIndex >= 0)
                    cmbComenzi.SelectedIndex = comandaIndex;
                
                dtpDataEmitere.Value = facturaEditata.DataEmitere;
                dtpDataScadenta.Value = facturaEditata.DataScadenta;
                txtTVA.Text = facturaEditata.TVA.ToString();
                cmbStatusPlata.SelectedItem = facturaEditata.StatusPlata;
                txtObservatii.Text = facturaEditata.Observatii;
                
                CalculeazaValoareCuTVA();
            }
        }

        private void cmbComenzi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbComenzi.SelectedIndex >= 0)
            {
                var comanda = comenzi[cmbComenzi.SelectedIndex];
                txtValoareTotala.Text = comanda.ValoareTotala.ToString("F2");
                CalculeazaValoareCuTVA();
            }
        }

        private void txtTVA_TextChanged(object sender, EventArgs e)
        {
            CalculeazaValoareCuTVA();
        }

        private void CalculeazaValoareCuTVA()
        {
            if (decimal.TryParse(txtValoareTotala.Text, out decimal valoare) && 
                decimal.TryParse(txtTVA.Text, out decimal tva))
            {
                decimal valoareCuTVA = valoare + (valoare * tva / 100);
                txtValoareCuTVA.Text = valoareCuTVA.ToString("F2");
            }
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                var comandaSelectata = comenzi[cmbComenzi.SelectedIndex];
                
                if (facturaEditata == null)
                {
                    var newFactura = new Facturi(
                        GetNextFacturaId(),
                        comandaSelectata.IdComanda,
                        comandaSelectata.IdClient,
                        decimal.Parse(txtValoareTotala.Text)
                    );
                    
                    newFactura.DataEmitere = dtpDataEmitere.Value;
                    newFactura.DataScadenta = dtpDataScadenta.Value;
                    newFactura.TVA = decimal.Parse(txtTVA.Text);
                    newFactura.StatusPlata = cmbStatusPlata.SelectedItem.ToString();
                    newFactura.Observatii = txtObservatii.Text.Trim();
                    newFactura.Client = comandaSelectata.Client;
                    newFactura.Comanda = comandaSelectata;
                    
                    facturi.Add(newFactura);
                }
                else
                {
                    facturaEditata.IdComanda = comandaSelectata.IdComanda;
                    facturaEditata.IdClient = comandaSelectata.IdClient;
                    facturaEditata.ValoareTotala = decimal.Parse(txtValoareTotala.Text);
                    facturaEditata.DataEmitere = dtpDataEmitere.Value;
                    facturaEditata.DataScadenta = dtpDataScadenta.Value;
                    facturaEditata.TVA = decimal.Parse(txtTVA.Text);
                    facturaEditata.StatusPlata = cmbStatusPlata.SelectedItem.ToString();
                    facturaEditata.Observatii = txtObservatii.Text.Trim();
                    facturaEditata.Client = comandaSelectata.Client;
                    facturaEditata.Comanda = comandaSelectata;
                    facturaEditata.CalculeazaValoareCuTVA();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInput()
        {
            if (cmbComenzi.SelectedIndex == -1)
            {
                MessageBox.Show("Vă rugăm selectați o comandă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(txtTVA.Text, out decimal tva) || tva < 0)
            {
                MessageBox.Show("Vă rugăm introduceți un TVA valid!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTVA.Focus();
                return false;
            }

            return true;
        }

        private int GetNextFacturaId()
        {
            int maxId = 0;
            foreach (var factura in facturi)
            {
                if (factura.IdFactura > maxId)
                    maxId = factura.IdFactura;
            }
            return maxId + 1;
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
