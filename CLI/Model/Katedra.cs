using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    internal class Katedra:ISerializable
    {
        public int sifraKatedra {  get; set; }
        public string nazivKatedre {  get; set; }
        public string sefKatedre { get; set; }
        public List<Profesor> spisakProfesora { get; set; }

        public Katedra() { }

        public Katedra(int sifraKatedra, string nazivKatedre, string sefKatedre, List<Profesor> spisakProfesora)
        {
            this.sifraKatedra = sifraKatedra;
            this.nazivKatedre = nazivKatedre;
            this.sefKatedre = sefKatedre;
            this.spisakProfesora = spisakProfesora;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                sifraKatedra.ToString(),
                nazivKatedre,
                sefKatedre
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            sifraKatedra = int.Parse(values[0]);
            nazivKatedre = values[1];
            sefKatedre = values[2];
        }

        public override string ToString()
        {


            return "...";


        }
    }
}
