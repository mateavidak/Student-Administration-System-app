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
        public int indeksId { get; set; }
        public string oznakaSmjera {  get; set; }   
        public int brojUpisa { get; set; }
        public int godinaUpisa {  get; set; }   
        public Indeks() { } 


        public Indeks(int indeksId, string oznakaSmjera, int brojUpisa, int godinaUpisa)
        {
            this.indeksId = indeksId;
            this.oznakaSmjera = oznakaSmjera;
            this.brojUpisa = brojUpisa;
            this.godinaUpisa = godinaUpisa;
        }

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
                indeksId.ToString(),
                oznakaSmjera,
                brojUpisa.ToString(),
                godinaUpisa.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            indeksId = int.Parse(values[0]);
            oznakaSmjera = values[1];
            brojUpisa = int.Parse(values[2]);
            godinaUpisa = int.Parse(values[3]);

        }

        public override string ToString()
        {
            return $"Id: {indeksId,5} | Oznaka smera: {oznakaSmjera,3} | Broj upisa: {brojUpisa, 4} | Godina upisa: {godinaUpisa,4} |";
        
        
        }
    }
}
