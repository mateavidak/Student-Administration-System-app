using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public class Katedra:ISerializable
    {
        public int katedraId {  get; set; } 
        public int sifraKatedra {  get; set; }
        public string nazivKatedre {  get; set; }
        public string sefKatedre { get; set; }
        public List<Profesor> spisakProfesora { get; set; }

        public Katedra() { }

        public Katedra(int katedraId,int sifraKatedra, string nazivKatedre, string sefKatedre, List<Profesor> spisakProfesora)
        {
            this.katedraId = katedraId;
            this.sifraKatedra = sifraKatedra;
            this.nazivKatedre = nazivKatedre;
            this.sefKatedre = sefKatedre;
            this.spisakProfesora = spisakProfesora;
        }

        public Katedra(int sifraKatedra, string nazivKatedre, string sefKatedre, List<Profesor> spisakProfesora)
        {
            this.sifraKatedra = sifraKatedra;
            this.nazivKatedre = nazivKatedre;
            this.sefKatedre = sefKatedre;
            this.spisakProfesora = spisakProfesora;
        }

        public Katedra(int sifraKatedra, string nazivKatedre, string sefKatedre)
        {
            this.sifraKatedra = sifraKatedra;
            this.nazivKatedre = nazivKatedre;
            this.sefKatedre = sefKatedre;
          
        }


        public string[] ToCSV()
        {
            string[] csvValues =
            {
                katedraId.ToString(),
                sifraKatedra.ToString(),
                nazivKatedre,
                sefKatedre
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            katedraId = int.Parse(values[0]);
            sifraKatedra = int.Parse(values[1]);
            nazivKatedre = values[2];
            sefKatedre = values[3];
        }

        public override string ToString()
        {


            return $"Id: {katedraId,5} | Sifra katedre: {sifraKatedra,10} | Naiv katedre: {nazivKatedre,20} | Sef katedre: {sefKatedre,30} |";


        }
    }
}
