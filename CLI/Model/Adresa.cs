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

        public int adresaId {  get; set; }
        public string ulica {  get; set; }

        public int broj {  get; set; }

        public string grad {  get; set; }

        public string drzava { get; set; }

        public Adresa() {
           
        }

        public Adresa(int adresaId, string ulica, int broj, string grad, string drzava)
        {
            this.adresaId = adresaId;
            this.ulica = ulica;
            this.broj = broj;
            this.grad = grad;
            this.drzava = drzava;
        }

        public Adresa(string ulica, int broj, string grad, string drzava)
        {
            this.ulica = ulica;
            this.broj = broj;
            this.grad = grad;
            this.drzava = drzava;
        }

        public override string ToString() {
            return $"Ulica: {ulica,20} | Broj: {broj,3} | Grad: {grad,20} | Drzava: {drzava,20} |";
        
        
        }

        public string[] ToCSV()
        {
            string[] csvVrednosti = 
            {
                adresaId.ToString(),
                ulica,
                broj.ToString(),
                grad,
                drzava
            };

            return csvVrednosti;
        }

        public void FromCSV(string[] vrednosti)
        {
            adresaId = int.Parse(vrednosti[0]);
            ulica = vrednosti[1];
            broj = int.Parse(vrednosti[2]);
            grad = vrednosti[3];
            drzava = vrednosti[4];
        }


    }
}
