using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public enum Ocjene {sest=6,sedam=7,osam=8,devet=9,deset=10}
    public class OcenaNaIspitu : ISerializable
    {
        public int OcjenaId {  get; set; }

        
        public string StudentKojiJePolozioIspit { get; set; } 
        public string Predmet { get; set; }

       
        public Ocjene Ocjene { get; set; } //od 6 do 10
        public DateOnly DatumPolaganjaIspita { get; set; }

        

        public OcenaNaIspitu() { }

        public OcenaNaIspitu(string studentKojiJePolozioIspit, string predmet,Ocjene ocjene,  DateOnly datumPolaganjaIspita)
        {
            this.StudentKojiJePolozioIspit = studentKojiJePolozioIspit;
            this.Predmet = predmet;
            this.Ocjene = ocjene;
            this.DatumPolaganjaIspita = datumPolaganjaIspita;
           
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                OcjenaId.ToString(),
                StudentKojiJePolozioIspit,
                Predmet,
                Ocjene.ToString(),
                DatumPolaganjaIspita.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values){
            OcjenaId = int.Parse(values[0]);
            StudentKojiJePolozioIspit=values[1];
            Predmet=values[2];
            if (values[3].Equals(6))
            {
                Ocjene = Ocjene.sest;
            }
            else if (values[3].Equals(7))
            {
                Ocjene = Ocjene.sedam;
            }
            else if (values[3].Equals(8))
            {
                Ocjene = Ocjene.osam;
            }
            else if (values[3].Equals(9))
            {
                Ocjene = Ocjene.devet;
            }
            else if (values[3].Equals(10))
            {
                Ocjene = Ocjene.deset;
            }
            DatumPolaganjaIspita = DateOnly.Parse(values[4]);
            }

        public override string ToString()
        {
            return $"\nId: {OcjenaId} | Student koji je polozio ispit: {StudentKojiJePolozioIspit} | Predmet: {Predmet} | Ocjena: {Ocjene} | Datum polaganja ispita: {DatumPolaganjaIspita} |";
        }
    }
}
