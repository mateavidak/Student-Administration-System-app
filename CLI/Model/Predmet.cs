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
        public string Sifra {  get; set; }

        public string Naziv { get; set; }

        public Semestar Semestar {  get; set; }
        
        public int GodinaIzvodjenjaPredmeta { get; set; }

        public Profesor Profesor {  get; set; }

        public int Espb { get; set; }

        public int? ProfesorId => Profesor?.ProfId;




        public List<Student> Polozili { get; set; }

        public List<Student> NisuPolozili { get; set; }


        public Predmet() 
        {   
            
            Polozili = new List<Student>();
            NisuPolozili = new List<Student>();
        
        }

        public Predmet(int predmetId, string sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, Profesor profesor, int espb)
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

        public Predmet(string sifra, string naziv, Semestar semestar, int godina_izvodjenja_predmeta, Profesor profesor, int espb)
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
            string profIdString = (Profesor == null )? "" : Profesor.ProfId.ToString();

            return $"\nId: {PredmetId} | Sifra: {Sifra} |  Naziv: {Naziv} | Semestar: {Semestar} | Godina izvodjenja predmeta: {GodinaIzvodjenjaPredmeta,1} | Profesor: {profIdString} | Espb: {Espb,2} |";
        
        
        }

        public string[] ToCSV()
        {
            string profIdString = (Profesor == null) ? "" : Profesor.ProfId.ToString();

            string[] csvVrednosti =
            {
                PredmetId.ToString(),
                Sifra.ToString(),
                Naziv,
                Semestar.ToString(),
                GodinaIzvodjenjaPredmeta.ToString(),
                //Profesor.ProfId.ToString(),
                profIdString,
                Espb.ToString(),
           
            };
            return csvVrednosti;
        }

        /* staro        public void FromCSV(string[] vrednosti)
                {
                    PredmetId = int.Parse(vrednosti[0]);
                    Sifra =vrednosti[1];
                    Naziv = vrednosti[2];
                    if (vrednosti[3].Equals("Letnji"))
                        Semestar = Semestar.Letnji;
                    else
                        Semestar = Semestar.Zimski;
                    GodinaIzvodjenjaPredmeta = int.Parse(vrednosti[4]);

                    if (string.IsNullOrEmpty(vrednosti[5]))
                        Profesor = null;
                    else
                    {
                        if (Profesor == null)
                        {
                            Profesor = new Profesor(); // Inicijalizujte objekat Profesor
                        }

                        Profesor.ProfId = int.Parse(vrednosti[5]);
                    }
                    Espb = int.Parse(vrednosti[6]);

                }*/
        public int? TempProfesorId { get; set; } 

        public void FromCSV(string[] vrednosti)
        {
            PredmetId = int.Parse(vrednosti[0]);
            Sifra = vrednosti[1];
            Naziv = vrednosti[2];
            Semestar = vrednosti[3] == "Letnji" ? Semestar.Letnji : Semestar.Zimski;
            GodinaIzvodjenjaPredmeta = int.Parse(vrednosti[4]);

            TempProfesorId = string.IsNullOrEmpty(vrednosti[5]) ? null : int.Parse(vrednosti[5]);
            Espb = int.Parse(vrednosti[6]);
        }


    }
}
