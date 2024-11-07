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
        public int predmetId {  get; set; }
        public int sifra {  get; set; }

        public string naziv { get; set; }

        public Semestar semestar {  get; set; }
        
        public int godina_izvodjenja_predmeta { get; set; }

        public string profesor {  get; set; }

        public int espb { get; set; }

       
        public List<Student> polozili { get; set; }

        public List<Student> nisu_polozili { get; set; }


        public Predmet() 
        {   
            
            polozili = new List<Student>();
            nisu_polozili = new List<Student>();
        
        }

        public Predmet(int predmetId, int sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, string profesor, int espb)
        {
            this.predmetId = predmetId;
            this.sifra = sifra;
            this.naziv = naziv;
            this.semestar = semestar;
            this.godina_izvodjenja_predmeta = godina_izvodjenja_predmeta;
            this.profesor = profesor;
            this.espb = espb;
            this.polozili = polozili;
            this.nisu_polozili = nisu_polozili;
        }

        public Predmet(int sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, string profesor, int espb)
        {
            this.sifra = sifra;
            this.naziv = naziv;
            this.semestar = semestar;
            this.godina_izvodjenja_predmeta = godina_izvodjenja_predmeta;
            this.profesor = profesor;
            this.espb = espb;
            this.polozili = polozili;
            this.nisu_polozili = nisu_polozili;
        }

        public override string ToString() { 
            return $"\nId: {predmetId} | Sifra: {sifra} |  Naziv: {naziv} | Semestar: {semestar} | Godina izvodjenja predmeta: {godina_izvodjenja_predmeta,1} | Profesor: {profesor} | Espb: {espb,2} |";
        
        
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
                predmetId.ToString(),
                sifra.ToString(),
                naziv,
                semestar.ToString(),
                godina_izvodjenja_predmeta.ToString(),
                profesor,
                espb.ToString(),
           
            };
            return csvVrednosti;
        }

        public void FromCSV(string[] vrednosti)
        {
            predmetId = int.Parse(vrednosti[0]);
            sifra =int.Parse(vrednosti[1]);
            naziv = vrednosti[2];
            if (vrednosti[3].Equals("Letnji"))
                semestar = Semestar.Letnji;
            else
                semestar = Semestar.Zimski;
            godina_izvodjenja_predmeta = int.Parse(vrednosti[4]);
            profesor = vrednosti[5];
            espb = int.Parse(vrednosti[6]);
            
        }
    }
}
