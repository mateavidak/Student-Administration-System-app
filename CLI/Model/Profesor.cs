using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Serialization;
using System.Net;
using System.Xml.Linq;

namespace CLI.Model
{
    public class Profesor : ISerializable
    {

        public int profId { get; set; }
        public string prezime {  get; set; }

        public string ime { get; set; }

        public DateOnly datum_rodjenja { get; set; }

       public Adresa adresa { get; set; }

        public string telefon { get; set; }

        public string email { get; set; }

        public string broj_licne_karte { get; set; }

        public string zvanje { get; set; }

        public int godine_staza { get; set; }

        public List<Predmet> predmeti_predaje { get; set; }
        //lista predmeta na kojima predaje


        public Profesor()
        {
            predmeti_predaje = new List<Predmet>();
        }


        public Profesor(int profId, string prezime, string ime, DateOnly datum_rodjenja, Adresa adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza)
        {
            this.profId = profId;
            this.prezime = prezime;
            this.ime = ime;
            this.datum_rodjenja = datum_rodjenja;
            this.adresa = adresa;
            this.telefon = telefon;
            this.email = email;
            this.broj_licne_karte = broj_licne_karte;
            this.zvanje = zvanje;
            this.godine_staza = godine_staza;
            predmeti_predaje = new List<Predmet>();
        }
        public Profesor(string prezime, string ime, DateOnly datum_rodjenja, Adresa adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza)
        {
            this.prezime = prezime;
            this.ime = ime;
            this.datum_rodjenja = datum_rodjenja;
            this.adresa = adresa;
            this.telefon = telefon;
            this.email = email;
            this.broj_licne_karte = broj_licne_karte;
            this.zvanje = zvanje;
            this.godine_staza = godine_staza;
            predmeti_predaje = new List<Predmet>();
        }

        public override string ToString()
        {
            return $"\nId: {profId} | Prezime: {prezime} | Ime: {ime} | Datum rodjenja: {datum_rodjenja} | Broj telefona: {telefon,10} | Email: {email} | Broj licne karte: {broj_licne_karte,10} | Zvanje: {zvanje} | Godine staza: {godine_staza,2}  \nAdresa--> {adresa} |";
       
        
        }
        public void FromCSV(string[] vrednost)
        {
            profId = int.Parse(vrednost[0]);
            prezime = vrednost[1];
            ime = vrednost[2];
            datum_rodjenja = DateOnly.Parse(vrednost[3]);
            string ulica = vrednost[4];
            int broj = int.Parse(vrednost[5]);
            string grad = vrednost[6];
            string drzava = vrednost[7];
            adresa = new Adresa(ulica, broj, grad, drzava);
            telefon = vrednost[8];
            email = vrednost[9];
            broj_licne_karte = vrednost[10];
            zvanje = vrednost[11];
            godine_staza = int.Parse(vrednost[12]); 


        }
        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
                profId.ToString(),
                prezime.ToString(),
                ime.ToString(),
                datum_rodjenja.ToString(),
                adresa.ulica,
                adresa.broj.ToString(),
                adresa.grad,
                adresa.drzava,
                telefon.ToString(),
                email.ToString(),
                broj_licne_karte.ToString(),
                zvanje.ToString(),
                godine_staza.ToString()
            };

            return csvVrednosti;
        }
    }
}
