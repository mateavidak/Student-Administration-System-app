using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public enum Status { B,S}
    public class Student : ISerializable
    {
        public string prezime { get; set; }
        public string ime { get; set; }
        public DateTime datumRodjenja { get; set; }

        public string adresa { get; set; }

        public string kontaktTelefon { get; set; }

        public string emailadresa { get; set; }

        public int brojIndeksa { get; set; }

        public int trenutnaGodinaStudija { get; set; }

        //enum dodati

        public int prosjecnaOcjena { get; set; }

        public Status status { get; set; }


        // public List<Ocjena> spisakPolozenihIspita 
        // public List<Nepolozeni mzd ili kao isto ocjene pa akoje nema
        //kasnije cu ovo, kad dodam te klase


        //implementirati konstrukture

        public Student() { }

        public Student(string prezime, string ime, DateTime datumRodjenja, string adresa, string kontaktTelefon, string emailadresa, int brojIndeksa, int trenutnaGodinaStudija, int prosjecnaOcjena)
        {
            this.prezime = prezime;
            this.ime = ime;
            this.datumRodjenja = datumRodjenja;
            this.adresa = adresa;
            this.kontaktTelefon = kontaktTelefon;
            this.emailadresa = emailadresa;
            this.brojIndeksa = brojIndeksa;
            this.trenutnaGodinaStudija = trenutnaGodinaStudija;
            this.prosjecnaOcjena = prosjecnaOcjena;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
            prezime.ToString(),
            ime.ToString(),
            datumRodjenja.ToString(),
            adresa.ToString(),
            kontaktTelefon.ToString(),
            emailadresa.ToString(),
            brojIndeksa.ToString(),
            trenutnaGodinaStudija.ToString(),
            prosjecnaOcjena.ToString(),
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            prezime = values[0];
            ime = values[1];
            datumRodjenja = DateTime.Parse(values[2]);
            adresa = values[3];
            kontaktTelefon = values[4];
            emailadresa = values[5];
            brojIndeksa = int.Parse(values[6]);
            trenutnaGodinaStudija = int.Parse(values[7]);
            prosjecnaOcjena = int.Parse(values[8]);
            if (values[9].Equals("B"))
            {
                status = Status.B; 
            }
            else
            {
                status = Status.A;
            }

        }

        public override string ToString()
        {
            return "...";//kasnije
        }


    }
}
