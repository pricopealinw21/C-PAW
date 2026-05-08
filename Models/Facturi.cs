using System;

namespace LivrariDomiciliu.Models
{
    public class Facturi
    {
        public int IdFactura { get; set; }
        public int IdComanda { get; set; }
        public int IdClient { get; set; }
        public DateTime DataEmitere { get; set; }
        public DateTime DataScadenta { get; set; }
        public decimal ValoareTotala { get; set; }
        public decimal TVA { get; set; }
        public decimal ValoareCuTVA { get; set; }
        public string NumarFactura { get; set; }
        public string StatusPlata { get; set; }
        public string Observatii { get; set; }
        
        public Comenzi Comanda { get; set; }
        public Clienti Client { get; set; }

        public enum StatusPlataEnum
        {
            Neplatita,
            PartialPlatita,
            Platita,
            Restanta
        }

        public Facturi()
        {
            DataEmitere = DateTime.Now;
            DataScadenta = DataEmitere.AddDays(30);
            TVA = 19;
            StatusPlata = StatusPlataEnum.Neplatita.ToString();
            GenereazaNumarFactura();
        }

        public Facturi(int idFactura, int idComanda, int idClient, decimal valoareTotala)
        {
            IdFactura = idFactura;
            IdComanda = idComanda;
            IdClient = idClient;
            ValoareTotala = valoareTotala;
            DataEmitere = DateTime.Now;
            DataScadenta = DataEmitere.AddDays(30);
            TVA = 19;
            StatusPlata = StatusPlataEnum.Neplatita.ToString();
            CalculeazaValoareCuTVA();
            GenereazaNumarFactura();
        }

        public void CalculeazaValoareCuTVA()
        {
            ValoareCuTVA = ValoareTotala + (ValoareTotala * TVA / 100);
        }

        public void GenereazaNumarFactura()
        {
            NumarFactura = $"FAC-{DateTime.Now:yyyyMM}-{IdFactura:D4}";
        }

        public void ActualizeazaStatusPlata(StatusPlataEnum nouStatus)
        {
            StatusPlata = nouStatus.ToString();
        }

        public bool EsteScadenta()
        {
            return DateTime.Now > DataScadenta && StatusPlata != StatusPlataEnum.Platita.ToString();
        }

        public int ZilePanaLaScadenta()
        {
            if (StatusPlata == StatusPlataEnum.Platita.ToString())
                return 0;
            
            return (DataScadenta - DateTime.Now).Days;
        }

        public override string ToString()
        {
            return $"Factura #{NumarFactura} - {Client?.NumeComplet} - {ValoareCuTVA:C} - {StatusPlata}";
        }
    }
}
