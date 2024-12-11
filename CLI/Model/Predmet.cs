using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Serialization;

namespace CLI.Model
{

    public enum Semestar { Letnji, Zimski };
    public class Predmet : ISerializable
    {
        public int PredmetId {  get; set; }
        public int Sifra {  get; set; }

        public string Naziv { get; set; }

        public Semestar Semestar {  get; set; }
        
        public int GodinaIzvodjenjaPredmeta { get; set; }

        public Profesor Profesor {  get; set; }

        public int Espb { get; set; }


       
        public List<Student> Polozili { get; set; }

        public List<Student> NisuPolozili { get; set; }


        public Predmet() 
        {   
            
            Polozili = new List<Student>();
            NisuPolozili = new List<Student>();
        
        }

        public Predmet(int predmetId, int sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, Profesor profesor, int espb)
        {
            this.PredmetId = predmetId;
            this.Sifra = sifra;
            this.Naziv = naziv;
            this.Semestar = semestar;
            this.GodinaIzvodjenjaPredmeta = godina_izvodjenja_predmeta;
            this.Profesor = profesor;
            this.Espb = espb;
            this.Polozili = Polozili;
            this.NisuPolozili = NisuPolozili;
        }

        public Predmet(int sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, Profesor profesor, int espb)
        {
            this.Sifra = sifra;
            this.Naziv = naziv;
            this.Semestar = semestar;
            this.GodinaIzvodjenjaPredmeta = godina_izvodjenja_predmeta;
            this.Profesor = profesor;
            this.Espb = espb;
            this.Polozili = Polozili;
            this.NisuPolozili = NisuPolozili;
        }

        public override string ToString() { 
            return $"\nId: {PredmetId} | Sifra: {Sifra} |  Naziv: {Naziv} | Semestar: {Semestar} | Godina izvodjenja predmeta: {GodinaIzvodjenjaPredmeta,1} | Profesor: {Profesor.ProfId} | Espb: {Espb,2} |";
        
        
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
                PredmetId.ToString(),
                Sifra.ToString(),
                Naziv,
                Semestar.ToString(),
                GodinaIzvodjenjaPredmeta.ToString(),
                Profesor.ProfId.ToString(),
                //Profesor.Prezime,
                //Profesor.Ime,
                //Profesor.DatumRodjenja.ToString(),
               // Profesor.Adresa.Ulica,
               // Profesor.Adresa.Broj,
               // Profesor.Adresa.Grad,
               // Profesor.Adresa.Drzava,
               // Profesor.Telefon.ToString(),
                //Profesor.Email.ToString(),
                //Profesor.BrojLicneKarte.ToString(),
               // Profesor.Zvanje.ToString(),
                //Profesor.GodineStaza.ToString(),
                Espb.ToString(),
           
            };
            return csvVrednosti;
        }

        public void FromCSV(string[] vrednosti)
        {
            PredmetId = int.Parse(vrednosti[0]);
            Sifra =int.Parse(vrednosti[1]);
            Naziv = vrednosti[2];
            if (vrednosti[3].Equals("Letnji"))
                Semestar = Semestar.Letnji;
            else
                Semestar = Semestar.Zimski;
            GodinaIzvodjenjaPredmeta = int.Parse(vrednosti[4]);

            if (Profesor == null)
            {
                Profesor = new Profesor(); // Inicijalizujte objekat Profesor
            }

            Profesor.ProfId = int.Parse(vrednosti[5]);
            //string Prezime = vrednosti[6];
           // string Ime = vrednosti[7];
             // DateOnly Datum = DateOnly.Parse(vrednosti[8]);
             // string Ulica = vrednosti[9];
             // string Broj = vrednosti[10];
              //string Grad = vrednosti[11];
             // string Drzava = vrednosti[12];
             // Adresa Adresa = new Adresa(Ulica, Broj, Grad, Drzava);
             // string Telefon = vrednosti[13];
              //string Email = vrednosti[14];
              //string BrojLicneKarte = vrednosti[15];
              //string Zvanje = vrednosti[16];
             // int GodineStaza = int.Parse(vrednosti[17]);
           // Profesor = new Profesor(ProfId, Prezime, Ime, Datum, Adresa, Telefon, Email, BrojLicneKarte, Zvanje, GodineStaza);
            //Profesor = new Profesor(Prezime, Ime);
            Espb = int.Parse(vrednosti[6]);

        }
    }
}
