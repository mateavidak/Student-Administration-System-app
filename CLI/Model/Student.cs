using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public enum Status { B,S};
    public class Student : ISerializable
    {
        public int studentId {  get; set; } //DAO
        public string prezime { get; set; }
        public string ime { get; set; }
        public DateOnly datumRodjenja { get; set; }

        public Adresa adresa { get; set; }

        public string kontaktTelefon { get; set; }

        public string emailadresa { get; set; }

        public Indeks indeks { get; set; }

        public int trenutnaGodinaStudija { get; set; }

        //enum dodati

        public double prosjecnaOcjena { get; set; }

        public Status status { get; set; }


         public List<Predmet> spisakPolozenihIspita { get; set; }
         public List<Predmet> spisakNepolozenihIspita { get; set; }


        //implementirati konstrukture

        

        public Student()
        {
            spisakPolozenihIspita = new List<Predmet>();
            spisakNepolozenihIspita = new List<Predmet>();
        }
        public Student(int studentId, string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, int brojIndeksa, int trenutnaGodinaStudija, double prosjecnaOcjena, Status status)
        {
            this.studentId = studentId;
            this.prezime = prezime;
            this.ime = ime;
            this.datumRodjenja = datumRodjenja;
            this.adresa = adresa;
            this.kontaktTelefon = kontaktTelefon;
            this.emailadresa = emailadresa;
            this.indeks = indeks;
            this.trenutnaGodinaStudija = trenutnaGodinaStudija;
            this.prosjecnaOcjena = prosjecnaOcjena;
            this.status = status;
            spisakPolozenihIspita = new List<Predmet>();
            spisakNepolozenihIspita = new List<Predmet>();
        }

        public Student(string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, Indeks indeks, int trenutnaGodinaStudija, double prosjecnaOcjena,Status status)
        {
            this.prezime = prezime;
            this.ime = ime;
            this.datumRodjenja = datumRodjenja;
            this.adresa = adresa;
            this.kontaktTelefon = kontaktTelefon;
            this.emailadresa = emailadresa;
            this.indeks = indeks;
            this.trenutnaGodinaStudija = trenutnaGodinaStudija;
            this.prosjecnaOcjena = prosjecnaOcjena;
            this.status = status;
            spisakPolozenihIspita = new List<Predmet>();
            spisakNepolozenihIspita = new List<Predmet>();
        }

        public string[] ToCSV()
        {
            
            string[] csvValues =
            {
            studentId.ToString(),
            prezime,
            ime,
            datumRodjenja.ToString(),
            adresa.ulica, 
            adresa.broj.ToString(),
            adresa.grad,
            adresa.drzava,
            kontaktTelefon,
            emailadresa,
            indeks.oznakaSmjera,
            indeks.brojUpisa.ToString(),
            indeks.godinaUpisa.ToString(),
            trenutnaGodinaStudija.ToString(),
            (prosjecnaOcjena = Math.Round(prosjecnaOcjena, 2)).ToString(), //provera
            status.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            studentId = int.Parse(values[0]);
            prezime = values[1];
            ime = values[2];
            datumRodjenja = DateOnly.Parse(values[3]);
            string ulica = values[4];
            int broj = int.Parse(values[5]);
            string grad = values[6];
            string drzava = values[7];
            adresa = new Adresa(ulica, broj, grad, drzava);

            kontaktTelefon = values[8];
            emailadresa = values[9];

            string oznakaSmjera = values[10];
            int brojUpisa =int.Parse( values[11]);
            int godinaUpisa = int.Parse(values[12]);
            indeks = new Indeks(oznakaSmjera,brojUpisa,godinaUpisa);
            trenutnaGodinaStudija = int.Parse(values[13]);
            //prosjecnaOcjena = double.Parse(values[14]);
            prosjecnaOcjena = double.Parse(values[14], System.Globalization.CultureInfo.InvariantCulture);
            if (values[15].Equals("B"))
            {
                status = Status.B; 
            }
            else
            {
                status = Status.S;
            }
            

        }

        public override string ToString()
        {
            return $"Student id: {studentId} | Prezime: {prezime} | Ime: {ime} | Datum rodjenja: {datumRodjenja} Adresa :{adresa} | Kontakt telefon: {kontaktTelefon,10} | Email adresa {emailadresa} | Indeks:  {indeks} | Trenutna godina studija {trenutnaGodinaStudija,1} | Prosjecna ocjena: { prosjecnaOcjena,4}  | Status {status} | "; 
        }


    }
}
