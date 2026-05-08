using System;

namespace LivrariDomiciliu.Models
{
    public class Clienti
    {
        public int IdClient { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Adresa { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime DataInregistrare { get; set; }

        public Clienti()
        {
            DataInregistrare = DateTime.Now;
        }

        public Clienti(int idClient, string nume, string prenume, string adresa, string telefon, string email)
        {
            IdClient = idClient;
            Nume = nume;
            Prenume = prenume;
            Adresa = adresa;
            Telefon = telefon;
            Email = email;
            DataInregistrare = DateTime.Now;
        }

        public string NumeComplet => $"{Nume} {Prenume}";

        public override string ToString()
        {
            return $"{NumeComplet} - {Adresa}";
        }
    }
}
