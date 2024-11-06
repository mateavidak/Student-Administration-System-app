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

       public Adresa Adresa { get; set; }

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


        public Profesor(int profId, string prezime, string ime, DateOnly datum_rodjenja, Adresa Adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza)
        {
            this.profId = profId;
            this.prezime = prezime;
            this.ime = ime;
            this.datum_rodjenja = datum_rodjenja;
            this.Adresa = Adresa;
            this.telefon = telefon;
            this.email = email;
            this.broj_licne_karte = broj_licne_karte;
            this.zvanje = zvanje;
            this.godine_staza = godine_staza;
            predmeti_predaje = new List<Predmet>();
        }
        public Profesor(string prezime, string ime, DateOnly datum_rodjenja, Adresa Adresa, string telefon, string email, string broj_licne_karte, string zvanje, int godine_staza)
        {
            this.prezime = prezime;
            this.ime = ime;
            this.datum_rodjenja = datum_rodjenja;
            this.Adresa = Adresa;
            this.telefon = telefon;
            this.email = email;
            this.broj_licne_karte = broj_licne_karte;
            this.zvanje = zvanje;
            this.godine_staza = godine_staza;
            predmeti_predaje = new List<Predmet>();
        }

        public override string ToString()
        {
            return $"Id: {profId,5} | Prezime: {prezime,2} | Ime: {ime,2} | Datum rodjenja: {datum_rodjenja,2} | Broj telefona: {telefon,2} | Email: {email,2} | Broj licne karte: {broj_licne_karte,2} | Zvanje: {zvanje,2} | Godine staza: {godine_staza,2} | Adresa: {adresa, 20} |";
       
        
        }
        public void FromCSV(string[] vrednost)
        {
            profId = int.Parse(vrednost[0]);
            prezime = vrednost[1];
            ime = vrednost[2];
            datum_rodjenja = DateOnly.Parse(vrednost[3]);
            Adresa = new Adresa(int.Parse(vrednost[4]), vrednost[5], int.Parse(vrednost[6]), vrednost[7], vrednost[8]);
            telefon = vrednost[9];
            email = vrednost[10];
            broj_licne_karte = vrednost[11];
            zvanje = vrednost[12];
            godine_staza = int.Parse(vrednost[13]); 


        }
        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
                profId.ToString(),
                prezime.ToString(),
                ime.ToString(),
                datum_rodjenja.ToString(),
                Adresa.ToString(),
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
