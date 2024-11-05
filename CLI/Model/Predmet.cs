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
        public int sifra {  get; set; }

        public string naziv { get; set; }

        public Semestar semestar {  get; set; }
        
        public int godina_izvodjenja_predmeta { get; set; }

        public string profesor {  get; set; }

        public int espb { get; set; }

        public List<Student> studenti { get; set; }
        public List<Student> polozili { get; set; }

        public List<Student> nisu_polozili { get; set; }


        public Predmet() 
        {   
            studenti = new List<Student>();
            polozili = new List<Student>();
            nisu_polozili = new List<Student>();
        
        }


        public Predmet(int sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, string profesor, int espb, List<Student> studenti, List<Student> polozili, List<Student> nisu_polozili)
        {
            this.sifra = sifra;
            this.naziv = naziv;
            this.semestar = semestar;
            this.godina_izvodjenja_predmeta = godina_izvodjenja_predmeta;
            this.profesor = profesor;
            this.espb = espb;
            this.studenti = studenti;
            this.polozili = polozili;
            this.nisu_polozili = nisu_polozili;
        }

        public override string ToString() {
            return "..."; //kasnije
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti =
            {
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
            sifra =int.Parse(vrednosti[0]);
            naziv = vrednosti[1];
            if (vrednosti[2].Equals("Letnji"))
                semestar = Semestar.Letnji;
            else
                semestar = Semestar.Zimski;
            godina_izvodjenja_predmeta = int.Parse(vrednosti[3]);
            profesor = vrednosti[4];
            espb = int.Parse(vrednosti[5]);
            
        }
    }
}
