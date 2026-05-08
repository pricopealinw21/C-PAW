using LivrariDomiciliu.Models;
using LivrariDomiciliu.Forms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LivrariDomiciliu
{
    public partial class MainForm : Form
    {
        private List<Clienti> clienti;
        private List<Comenzi> comenzi;
        private List<Facturi> facturi;

        public MainForm()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            clienti = new List<Clienti>();
            comenzi = new List<Comenzi>();
            facturi = new List<Facturi>();
            
            LoadSampleData();
            RefreshAllLists();
        }

        private void LoadSampleData()
        {
            var client1 = new Clienti(1, "Popescu", "Ion", "Str. Principală nr. 1, București", "0722123456", "ion.popescu@email.com");
            var client2 = new Clienti(2, "Ionescu", "Maria", "Str. Lumină nr. 5, Cluj-Napoca", "0733123456", "maria.ionescu@email.com");
            
            clienti.Add(client1);
            clienti.Add(client2);

            var comanda1 = new Comenzi(1, 1, "Str. Principală nr. 1, București", DateTime.Now.AddDays(2));
            comanda1.Client = client1;
            comanda1.AdaugaProdus(new ProduseComanda(1, "Laptop", 2500m, 1, "Laptop gaming"));
            comanda1.AdaugaProdus(new ProduseComanda(2, "Mouse", 150m, 1, "Mouse wireless"));
            comanda1.ActualizeazaStatus(Comenzi.StatusComandaEnum.Confirmata);
            
            var comanda2 = new Comenzi(2, 2, "Str. Lumină nr. 5, Cluj-Napoca", DateTime.Now.AddDays(1));
            comanda2.Client = client2;
            comanda2.AdaugaProdus(new ProduseComanda(3, "Telefon", 1800m, 1, "Smartphone Android"));
            comanda2.ActualizeazaStatus(Comenzi.StatusComandaEnum.InLivrare);

            comenzi.Add(comanda1);
            comenzi.Add(comanda2);

            var factura1 = new Facturi(1, 1, 1, comanda1.ValoareTotala);
            factura1.Client = client1;
            factura1.Comanda = comanda1;
            factura1.ActualizeazaStatusPlata(Facturi.StatusPlataEnum.Neplatita);

            var factura2 = new Facturi(2, 2, 2, comanda2.ValoareTotala);
            factura2.Client = client2;
            factura2.Comanda = comanda2;
            factura2.ActualizeazaStatusPlata(Facturi.StatusPlataEnum.Platita);

            facturi.Add(factura1);
            facturi.Add(factura2);
        }

        private void RefreshAllLists()
        {
            lstClienti.Items.Clear();
            foreach (var client in clienti)
            {
                lstClienti.Items.Add(client.ToString());
            }

            lstComenzi.Items.Clear();
            foreach (var comanda in comenzi)
            {
                lstComenzi.Items.Add(comanda.ToString());
            }

            lstFacturi.Items.Clear();
            foreach (var factura in facturi)
            {
                lstFacturi.Items.Add(factura.ToString());
            }
        }

        private void btnAdaugaClient_Click(object sender, EventArgs e)
        {
            var form = new ClientForm(clienti);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshAllLists();
            }
        }

        private void btnAdaugaComanda_Click(object sender, EventArgs e)
        {
            var form = new ComandaForm(comenzi, clienti);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshAllLists();
            }
        }

        private void btnAdaugaFactura_Click(object sender, EventArgs e)
        {
            var form = new FacturaForm(facturi, comenzi, clienti);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshAllLists();
            }
        }

        private void lstClienti_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstClienti.SelectedIndex >= 0)
            {
                var client = clienti[lstClienti.SelectedIndex];
                txtDetaliiClient.Text = $"ID: {client.IdClient}\n" +
                                      $"Nume: {client.NumeComplet}\n" +
                                      $"Adresă: {client.Adresa}\n" +
                                      $"Telefon: {client.Telefon}\n" +
                                      $"Email: {client.Email}\n" +
                                      $"Data înregistrare: {client.DataInregistrare:dd.MM.yyyy}";
            }
        }

        private void lstComenzi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstComenzi.SelectedIndex >= 0)
            {
                var comanda = comenzi[lstComenzi.SelectedIndex];
                txtDetaliiComanda.Text = $"ID Comandă: {comanda.IdComanda}\n" +
                                        $"Client: {comanda.Client?.NumeComplet}\n" +
                                        $"Data comandă: {comanda.DataComanda:dd.MM.yyyy HH:mm}\n" +
                                        $"Data livrare: {comanda.DataLivrarePreconizata:dd.MM.yyyy}\n" +
                                        $"Adresă livrare: {comanda.AdresaLivrare}\n" +
                                        $"Status: {comanda.StatusComanda}\n" +
                                        $"Valoare: {comanda.ValoareTotala:C}\n" +
                                        $"Produse: {comanda.Produse.Count}";
            }
        }

        private void lstFacturi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFacturi.SelectedIndex >= 0)
            {
                var factura = facturi[lstFacturi.SelectedIndex];
                txtDetaliiFactura.Text = $"Număr factură: {factura.NumarFactura}\n" +
                                       $"Client: {factura.Client?.NumeComplet}\n" +
                                       $"Data emitere: {factura.DataEmitere:dd.MM.yyyy}\n" +
                                       $"Data scadență: {factura.DataScadenta:dd.MM.yyyy}\n" +
                                       $"Valoare: {factura.ValoareTotala:C}\n" +
                                       $"TVA: {factura.TVA}%\n" +
                                       $"Valoare cu TVA: {factura.ValoareCuTVA:C}\n" +
                                       $"Status plată: {factura.StatusPlata}";
            }
        }
    }
}
