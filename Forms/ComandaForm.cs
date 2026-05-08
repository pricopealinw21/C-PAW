using LivrariDomiciliu.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LivrariDomiciliu.Forms
{
    public partial class ComandaForm : Form
    {
        private List<Comenzi> comenzi;
        private List<Clienti> clienti;
        private Comenzi comandaEditata;
        private List<ProduseComanda> produseComanda;

        public ComandaForm(List<Comenzi> comenziList, List<Clienti> clientiList, Comenzi comanda = null)
        {
            InitializeComponent();
            comenzi = comenziList;
            clienti = clientiList;
            comandaEditata = comanda;
            produseComanda = new List<ProduseComanda>();
            
            LoadClienti();
            LoadStatusuri();
            
            if (comandaEditata != null)
            {
                LoadComandaData();
                Text = "Editare Comandă";
            }
            else
            {
                Text = "Adăugare Comandă Nouă";
                dtpDataLivrare.Value = DateTime.Now.AddDays(1);
            }
        }

        private void LoadClienti()
        {
            cmbClienti.Items.Clear();
            foreach (var client in clienti)
            {
                cmbClienti.Items.Add($"{client.IdClient} - {client.NumeComplet}");
            }
            
            if (cmbClienti.Items.Count > 0)
                cmbClienti.SelectedIndex = 0;
        }

        private void LoadStatusuri()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("În Așteptare");
            cmbStatus.Items.Add("Confirmată");
            cmbStatus.Items.Add("În Livrare");
            cmbStatus.Items.Add("Livrată");
            cmbStatus.Items.Add("Anulată");
            
            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;
        }

        private void LoadComandaData()
        {
            if (comandaEditata != null)
            {
                cmbClienti.SelectedIndex = clienti.FindIndex(c => c.IdClient == comandaEditata.IdClient);
                txtAdresaLivrare.Text = comandaEditata.AdresaLivrare;
                dtpDataComanda.Value = comandaEditata.DataComanda;
                dtpDataLivrare.Value = comandaEditata.DataLivrarePreconizata;
                cmbStatus.SelectedItem = comandaEditata.StatusComanda;
                txtObservatii.Text = comandaEditata.Observatii;
                
                produseComanda = new List<ProduseComanda>(comandaEditata.Produse);
                RefreshProduseList();
            }
        }

        private void RefreshProduseList()
        {
            lstProduse.Items.Clear();
            foreach (var produs in produseComanda)
            {
                lstProduse.Items.Add(produs.ToString());
            }
            
            lblValoareTotala.Text = $"Valoare Totală: {CalculeazaValoareTotala():C}";
        }

        private decimal CalculeazaValoareTotala()
        {
            decimal total = 0;
            foreach (var produs in produseComanda)
            {
                total += produs.ValoareTotala;
            }
            return total;
        }

        private void btnAdaugaProdus_Click(object sender, EventArgs e)
        {
            var form = new ProdusForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var produs = form.GetProdus();
                if (produs != null)
                {
                    produs.IdProdus = GetNextProdusId();
                    produseComanda.Add(produs);
                    RefreshProduseList();
                }
            }
        }

        private void btnStergeProdus_Click(object sender, EventArgs e)
        {
            if (lstProduse.SelectedIndex >= 0)
            {
                produseComanda.RemoveAt(lstProduse.SelectedIndex);
                RefreshProduseList();
            }
        }

        private int GetNextProdusId()
        {
            int maxId = 0;
            foreach (var produs in produseComanda)
            {
                if (produs.IdProdus > maxId)
                    maxId = produs.IdProdus;
            }
            return maxId + 1;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (comandaEditata == null)
                {
                    var newComanda = new Comenzi(
                        GetNextComandaId(),
                        GetSelectedClientId(),
                        txtAdresaLivrare.Text.Trim(),
                        dtpDataLivrare.Value
                    );
                    
                    newComanda.DataComanda = dtpDataComanda.Value;
                    newComanda.StatusComanda = cmbStatus.SelectedItem.ToString();
                    newComanda.Observatii = txtObservatii.Text.Trim();
                    newComanda.Client = clienti[GetSelectedClientId() - 1];
                    
                    foreach (var produs in produseComanda)
                    {
                        newComanda.AdaugaProdus(produs);
                    }
                    
                    comenzi.Add(newComanda);
                }
                else
                {
                    comandaEditata.IdClient = GetSelectedClientId();
                    comandaEditata.AdresaLivrare = txtAdresaLivrare.Text.Trim();
                    comandaEditata.DataComanda = dtpDataComanda.Value;
                    comandaEditata.DataLivrarePreconizata = dtpDataLivrare.Value;
                    comandaEditata.StatusComanda = cmbStatus.SelectedItem.ToString();
                    comandaEditata.Observatii = txtObservatii.Text.Trim();
                    comandaEditata.Client = clienti[GetSelectedClientId() - 1];
                    
                    comandaEditata.Produse.Clear();
                    foreach (var produs in produseComanda)
                    {
                        comandaEditata.AdaugaProdus(produs);
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInput()
        {
            if (cmbClienti.SelectedIndex == -1)
            {
                MessageBox.Show("Vă rugăm selectați un client!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAdresaLivrare.Text))
            {
                MessageBox.Show("Vă rugăm introduceți adresa de livrare!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAdresaLivrare.Focus();
                return false;
            }

            if (produseComanda.Count == 0)
            {
                MessageBox.Show("Vă rugăm adăugați cel puțin un produs!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private int GetSelectedClientId()
        {
            if (cmbClienti.SelectedIndex >= 0)
            {
                var text = cmbClienti.SelectedItem.ToString();
                var parts = text.Split('-');
                if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int id))
                {
                    return id;
                }
            }
            return 1;
        }

        private int GetNextComandaId()
        {
            int maxId = 0;
            foreach (var comanda in comenzi)
            {
                if (comanda.IdComanda > maxId)
                    maxId = comanda.IdComanda;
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
