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
        public int ocjenaId {  get; set; }

        
        public string studentKojiJePolozioIspit { get; set; } 
        public string predmet { get; set; }

       
        public Ocjene ocjene { get; set; } //od 6 do 10
        public DateOnly datumPolaganjaIspita { get; set; }

        

        public OcenaNaIspitu() { }

        public OcenaNaIspitu(string studentKojiJePolozioIspit, string predmet,Ocjene ocjene,  DateOnly datumPolaganjaIspita)
        {
            this.studentKojiJePolozioIspit = studentKojiJePolozioIspit;
            this.predmet = predmet;
            this.ocjene = ocjene;
            this.datumPolaganjaIspita = datumPolaganjaIspita;
           
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                ocjenaId.ToString(),
                studentKojiJePolozioIspit,
                predmet,
                ocjene.ToString(),
                datumPolaganjaIspita.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values){
            ocjenaId = int.Parse(values[0]);
            studentKojiJePolozioIspit=values[1];
            predmet=values[2];
            if (values[3].Equals(6))
            {
                ocjene = Ocjene.sest;
            }
            else if (values[3].Equals(7))
            {
                ocjene = Ocjene.sedam;
            }
            else if (values[3].Equals(8))
            {
                ocjene = Ocjene.osam;
            }
            else if (values[3].Equals(9))
            {
                ocjene = Ocjene.devet;
            }
            else if (values[3].Equals(10))
            {
                ocjene = Ocjene.deset;
            }
            datumPolaganjaIspita = DateOnly.Parse(values[4]);
            }

        public override string ToString()
        {
            return $"Id: {ocjenaId,5} | Student koji je polozio ispit: {studentKojiJePolozioIspit,20} | Predmet: {predmet,20} | Ocjena: {ocjene} | Datum polaganja ispita: {datumPolaganjaIspita,15} |";
        }
    }
}
