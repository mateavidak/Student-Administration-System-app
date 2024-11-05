using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    internal class OcenaNaIspitu : ISerializable
    {
        public string studentKojiJePolozioIspit { get; set; } //po indeksu
        public string predmet { get; set; }
        public int brojcanaVrijednostOcjene { get; set; }  //od 6 do 10

        public DateTime datumPolaganjaIspita { get; set; }

        public OcenaNaIspitu() { }

        public OcenaNaIspitu(string studentKojiJePolozioIspit, string predmet, int brojcanaVrijednostOcjene, DateTime datumPolaganjaIspita)
        {
            this.studentKojiJePolozioIspit = studentKojiJePolozioIspit;
            this.predmet = predmet;
            this.brojcanaVrijednostOcjene = brojcanaVrijednostOcjene;
            this.datumPolaganjaIspita = datumPolaganjaIspita;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                studentKojiJePolozioIspit,
                predmet,
                brojcanaVrijednostOcjene.ToString(),
                datumPolaganjaIspita.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values){
            studentKojiJePolozioIspit=values[0];
            predmet=values[1];
            brojcanaVrijednostOcjene = int.Parse(values[2]);
            datumPolaganjaIspita = DateTime.Parse(values[3]);
            }
    }
}
