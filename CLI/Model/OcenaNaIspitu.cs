using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public enum Ocjene {sest=6,sedam=7,osam=8,devet=9,deset=10}
    public class OcenaNaIspitu : ISerializable
    {
        public int OcjenaId {  get; set; }

        
        public int StudentKojiJePolozioIspit { get; set; } 
        public int PredmetId { get; set; }

       
        public Ocjene Ocjene { get; set; } //od 6 do 10
        public DateOnly DatumPolaganjaIspita { get; set; }

        

        public OcenaNaIspitu() { }

        public OcenaNaIspitu(int studentKojiJePolozioIspit, int predmetId,Ocjene ocjene,  DateOnly datumPolaganjaIspita)
        {
            this.StudentKojiJePolozioIspit = studentKojiJePolozioIspit;
            this.PredmetId = predmetId;
            this.Ocjene = ocjene;
            this.DatumPolaganjaIspita = datumPolaganjaIspita;
           
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                OcjenaId.ToString(),
                StudentKojiJePolozioIspit.ToString(),
                PredmetId.ToString(),
                ((int)Ocjene).ToString(),
                DatumPolaganjaIspita.ToString("dd/M/yy", CultureInfo.InvariantCulture),
            };
            return csvValues;
        }

        public void FromCSV(string[] values){
            OcjenaId = int.Parse(values[0]);
            StudentKojiJePolozioIspit= int.Parse(values[1]);
            PredmetId =int.Parse(values[2]);
            int ocjenaInt = int.Parse(values[3]);
            if (ocjenaInt.Equals(6))
            {
                Ocjene = Ocjene.sest;
            }
            else if (ocjenaInt.Equals(7))
            {
                Ocjene = Ocjene.sedam;
            }
            else if (ocjenaInt.Equals(8))
            {
                Ocjene = Ocjene.osam;
            }
            else if (ocjenaInt.Equals(9))
            {
                Ocjene = Ocjene.devet;
            }
            else if (ocjenaInt.Equals(10))
            {
                Ocjene = Ocjene.deset;
            }
            DatumPolaganjaIspita= DateOnly.ParseExact(values[4], "dd/M/yy", CultureInfo.InvariantCulture);
        }

        public override string ToString()
        {
            return $"\nId: {OcjenaId} | Student koji je polozio ispit: {StudentKojiJePolozioIspit} | Predmet: {PredmetId} | Ocjena: {Ocjene} | Datum polaganja ispita: {DatumPolaganjaIspita} |";
        }
    }
}
