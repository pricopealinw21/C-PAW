using System;
using System.Collections.Generic;

namespace LivrariDomiciliu.Models
{
    public class Comenzi
    {
        public int IdComanda { get; set; }
        public int IdClient { get; set; }
        public DateTime DataComanda { get; set; }
        public DateTime DataLivrarePreconizata { get; set; }
        public DateTime? DataLivrareActuala { get; set; }
        public string AdresaLivrare { get; set; }
        public decimal ValoareTotala { get; set; }
        public string StatusComanda { get; set; }
        public string Observatii { get; set; }
        
        public Clienti Client { get; set; }
        public List<ProduseComanda> Produse { get; set; }

        public enum StatusComandaEnum
        {
            InAsteptare,
            Confirmata,
            InLivrare,
            Livrata,
            Anulata
        }

        public Comenzi()
        {
            DataComanda = DateTime.Now;
            Produse = new List<ProduseComanda>();
            StatusComanda = StatusComandaEnum.InAsteptare.ToString();
        }

        public Comenzi(int idComanda, int idClient, string adresaLivrare, DateTime dataLivrarePreconizata)
        {
            IdComanda = idComanda;
            IdClient = idClient;
            DataComanda = DateTime.Now;
            AdresaLivrare = adresaLivrare;
            DataLivrarePreconizata = dataLivrarePreconizata;
            Produse = new List<ProduseComanda>();
            StatusComanda = StatusComandaEnum.InAsteptare.ToString();
        }

        public void AdaugaProdus(ProduseComanda produs)
        {
            Produse.Add(produs);
            CalculeazaValoareTotala();
        }

        public void CalculeazaValoareTotala()
        {
            ValoareTotala = 0;
            foreach (var produs in Produse)
            {
                ValoareTotala += produs.Pret * produs.Cantitate;
            }
        }

        public void ActualizeazaStatus(StatusComandaEnum nouStatus)
        {
            StatusComanda = nouStatus.ToString();
            if (nouStatus == StatusComandaEnum.Livrata)
            {
                DataLivrareActuala = DateTime.Now;
            }
        }

        public override string ToString()
        {
            return $"Comanda #{IdComanda} - {Client?.NumeComplet} - {StatusComanda} - {ValoareTotala:C}";
        }
    }

    public class ProduseComanda
    {
        public int IdProdus { get; set; }
        public string NumeProdus { get; set; }
        public decimal Pret { get; set; }
        public int Cantitate { get; set; }
        public string Descriere { get; set; }

        public ProduseComanda()
        {
        }

        public ProduseComanda(int idProdus, string numeProdus, decimal pret, int cantitate, string descriere = "")
        {
            IdProdus = idProdus;
            NumeProdus = numeProdus;
            Pret = pret;
            Cantitate = cantitate;
            Descriere = descriere;
        }

        public decimal ValoareTotala => Pret * Cantitate;

        public override string ToString()
        {
            return $"{NumeProdus} - {Cantitate} x {Pret:C} = {ValoareTotala:C}";
        }
    }
}
