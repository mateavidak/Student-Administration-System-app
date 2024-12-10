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

        public string Broj {  get; set; }

        public string Grad {  get; set; }

        public string Drzava { get; set; }

        public Adresa() {
           
        }

        public Adresa(int adresaId, string ulica, string broj, string grad, string drzava)
        {
            this.AdresaId = adresaId;
            this.Ulica = ulica;
            this.Broj = broj;
            this.Grad = grad;
            this.Drzava = drzava;
        }

        public Adresa(string ulica, string broj, string grad, string drzava)
        {
            this.Ulica = ulica;
            this.Broj = broj;
            this.Grad = grad;
            this.Drzava = drzava;
        }

        public override string ToString() {
            return $"\nAdresa ID: {AdresaId} | Ulica: {Ulica} | Broj: {Broj,3} | Grad: {Grad} | Drzava: {Drzava} |";
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti = 
            {
                AdresaId.ToString(),
                Ulica,
                Broj,
                Grad,
                Drzava
            };

            return csvVrednosti;
        }

        public void FromCSV(string[] vrednosti)
        {
            AdresaId = int.Parse(vrednosti[0]);
            Ulica = vrednosti[1];
            Broj = vrednosti[2];
            Grad = vrednosti[3];
            Drzava = vrednosti[4];
        }


    }
}
