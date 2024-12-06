using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Serialization;

namespace CLI.Model
{
    public class Adresa : ISerializable
    {

        public int AdresaId {  get; set; }
        public string Ulica {  get; set; }

        public int Broj {  get; set; }

        public string Grad {  get; set; }

        public string Drzava { get; set; }

        public Adresa() {
           
        }

        public Adresa(int adresaId, string ulica, int broj, string grad, string drzava)
        {
            this.AdresaId = adresaId;
            this.Ulica = ulica;
            this.Broj = broj;
            this.Grad = grad;
            this.Drzava = drzava;
        }

        public Adresa(string ulica, int broj, string grad, string drzava)
        {
            this.Ulica = ulica;
            this.Broj = broj;
            this.Grad = grad;
            this.Drzava = drzava;
        }

        public override string ToString() {
            return $"\nUlica: {Ulica} | Broj: {Broj,3} | Grad: {Grad} | Drzava: {Drzava} |";
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti = 
            {
                //adresaId.ToString(),
                Ulica,
                Broj.ToString(),
                Grad,
                Drzava
            };

            return csvVrednosti;
        }

        public void FromCSV(string[] vrednosti)
        {
          //  adresaId = int.Parse(vrednosti[0]);
            Ulica = vrednosti[0];
            Broj = int.Parse(vrednosti[1]);
            Grad = vrednosti[2];
            Drzava = vrednosti[3];
        }


    }
}
