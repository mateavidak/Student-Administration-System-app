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
        public int KatedraId {  get; set; } 
        public int SifraKatedre {  get; set; }
        public string NazivKatedre {  get; set; }
        public int SefKatedre { get; set; } //to je profid
        public List<Profesor> SpisakProfesora { get; set; }

        public Katedra() {
            SpisakProfesora = new List<Profesor>();
        }

        public Katedra(int katedraId,int sifraKatedra, string nazivKatedre, int sefKatedre)
        {
            this.KatedraId = katedraId;
            this.SifraKatedre = sifraKatedra;
            this.NazivKatedre = nazivKatedre;
            this.SefKatedre = sefKatedre;
            this.SpisakProfesora = SpisakProfesora;
        }

        

        public Katedra(int sifraKatedra, string nazivKatedre, int sefKatedre)
        {
            this.SifraKatedre = sifraKatedra;
            this.NazivKatedre = nazivKatedre;
            this.SefKatedre = sefKatedre;
            this.SpisakProfesora = SpisakProfesora;
        }


        public string[] ToCSV()
        {
            string[] csvValues =
            {
                KatedraId.ToString(),
                SifraKatedre.ToString(),
                NazivKatedre,
                SefKatedre.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            KatedraId = int.Parse(values[0]);
            SifraKatedre = int.Parse(values[1]);
            NazivKatedre = values[2];
            SefKatedre = int.Parse(values[3]);
        }

        public override string ToString()
        {


            return $"\nKatedra Id: {KatedraId} | Sifra katedre: {SifraKatedre} | Naziv katedre: {NazivKatedre} | Sef katedre: {SefKatedre} ";


        }
    }
}
