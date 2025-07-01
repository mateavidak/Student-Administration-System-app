using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;
using System.Globalization;

namespace CLI.Model
{
    public class Profesor : ISerializable
    {

        public int ProfId { get; set; }
        public string Prezime {  get; set; }

        public string Ime { get; set; }

        public DateOnly DatumRodjenja { get; set; }

       public Adresa Adresa { get; set; }

        public string Telefon { get; set; }

        public string Email { get; set; }

        public string BrojLicneKarte { get; set; }

        public string Zvanje { get; set; }

        public int GodineStaza { get; set; }

        public List<Predmet> PredmetiPredaje { get; set; }
        //lista predmeta na kojima predaje

        public int KatedraId { get; set; }


        public Profesor()
        {
            PredmetiPredaje = new List<Predmet>();
        }

        public Profesor(string prezime, string ime) 
        {
            this.Prezime = prezime;
            this.Ime = ime;
        }
        public Profesor(int profId, string prezime, string ime, DateOnly datum_rodjenja, Adresa adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza, int katedraId)
        {
            this.ProfId = profId;
            this.Prezime = prezime;
            this.Ime = ime;
            this.DatumRodjenja = datum_rodjenja;
            this.Adresa = adresa;
            this.Telefon = telefon;
            this.Email = email;
            this.BrojLicneKarte = broj_licne_karte;
            this.Zvanje = zvanje;
            this.GodineStaza = godine_staza;
            PredmetiPredaje = new List<Predmet>();
            this.KatedraId = katedraId;
        }
        public Profesor(string prezime, string ime, DateOnly datum_rodjenja, Adresa adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza, int katedraId)
        {
            this.Prezime = prezime;
            this.Ime = ime;
            this.DatumRodjenja = datum_rodjenja;
            this.Adresa = adresa;
            this.Telefon = telefon;
            this.Email = email;
            this.BrojLicneKarte = broj_licne_karte;
            this.Zvanje = zvanje;
            this.GodineStaza = godine_staza;
            PredmetiPredaje = new List<Predmet>();
            this.KatedraId = -1;
        }

        public override string ToString()
        {
            return $"\nId: {ProfId} | Prezime: {Prezime} | Ime: {Ime} | Datum rodjenja: {DatumRodjenja} | Broj telefona: {Telefon,10} | Email: {Email} | Broj licne karte: {BrojLicneKarte,10} | Zvanje: {Zvanje} | Godine staza: {GodineStaza,2}  \nAdresa--> {Adresa} | Katedra: {KatedraId}";
       
        
        }
        public void FromCSV(string[] vrednost)
        {
            ProfId = int.Parse(vrednost[0]);
            Prezime = vrednost[1];
            Ime = vrednost[2];
            DatumRodjenja = DateOnly.ParseExact(vrednost[3], "d/M/yy", CultureInfo.InvariantCulture);
            int Id = int.Parse(vrednost[4]);
            string Ulica = vrednost[5];
            string Broj = vrednost[6];
            string Grad = vrednost[7];
            string Drzava = vrednost[8];
            Adresa = new Adresa(Id, Ulica, Broj, Grad, Drzava);
            Telefon = vrednost[9];
            Email = vrednost[10];
            BrojLicneKarte = vrednost[11];
            Zvanje = vrednost[12];
            GodineStaza = int.Parse(vrednost[13]);
            KatedraId = int.Parse(vrednost[14]);

        }
        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
                ProfId.ToString(),
                Prezime,
                Ime,
                DatumRodjenja.ToString("d/M/yy", CultureInfo.InvariantCulture),
                Adresa.AdresaId.ToString(),
                Adresa.Ulica,
                Adresa.Broj,
                Adresa.Grad,
                Adresa.Drzava,
                Telefon,
                Email,
                BrojLicneKarte,
                Zvanje,
                GodineStaza.ToString(),
                KatedraId.ToString()
            };

            return csvVrednosti;
        }
    }
}
