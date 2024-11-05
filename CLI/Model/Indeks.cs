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
        public string oznakaSmjera {  get; set; }   
        public int brojUpisa { get; set; }
        public int godinaUpisa {  get; set; }   
        public Indeks() { } 

        public Indeks(string oznakaSmjera, int brojUpisa, int godinaUpisa)
        {
            this.oznakaSmjera = oznakaSmjera;
            this.brojUpisa = brojUpisa;
            this.godinaUpisa = godinaUpisa;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                oznakaSmjera,
                brojUpisa.ToString(),
                godinaUpisa.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            oznakaSmjera = values[0];
            brojUpisa = int.Parse(values[1]);
            godinaUpisa = int.Parse(values[2]);

        }

        public override string ToString()
        {
            return "...";
        }
    }
}
