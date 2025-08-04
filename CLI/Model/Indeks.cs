using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public class Indeks : ISerializable
    {
        public int IndeksId { get; set; }
        public string OznakaSmjera {  get; set; }   
        public int BrojUpisa { get; set; }
        public int GodinaUpisa {  get; set; }   
        public Indeks() { } 


        public Indeks(int indeksId, string oznakaSmjera, int brojUpisa, int godinaUpisa)
        {
            this.IndeksId = indeksId;
            this.OznakaSmjera = oznakaSmjera;
            this.BrojUpisa = brojUpisa;
            this.GodinaUpisa = godinaUpisa;
        }

        public Indeks(string oznakaSmjera, int brojUpisa, int godinaUpisa)
        {
            this.OznakaSmjera = oznakaSmjera;
            this.BrojUpisa = brojUpisa;
            this.GodinaUpisa = godinaUpisa;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                IndeksId.ToString(),
                OznakaSmjera,
                BrojUpisa.ToString(),
                GodinaUpisa.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            IndeksId = int.Parse(values[0]);
            OznakaSmjera = values[1];
            BrojUpisa = int.Parse(values[2]);
            GodinaUpisa = int.Parse(values[3]);

        }

        public override string ToString()
        {
            return $"\nId indeksa: {IndeksId} | Oznaka smera: {OznakaSmjera} | Broj upisa: {BrojUpisa} | Godina upisa: {GodinaUpisa,1} |";
        
        
        }
    }
}
