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
        public int studentId {  get; set; } //DAO
        public string prezime { get; set; }
        public string ime { get; set; }
        public DateOnly datumRodjenja { get; set; }

        public Adresa Adresa { get; set; }

        public string kontaktTelefon { get; set; }

        public string emailadresa { get; set; }

        public int brojIndeksa { get; set; }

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
        public Student(int studentId, string prezime, string ime, DateOnly datumRodjenja, Adresa Adresa, string kontaktTelefon, string emailadresa, int brojIndeksa, int trenutnaGodinaStudija, double prosjecnaOcjena, Status status)
        {
            this.studentId = studentId;
            this.prezime = prezime;
            this.ime = ime;
            this.datumRodjenja = datumRodjenja;
            this.Adresa = Adresa;
            this.kontaktTelefon = kontaktTelefon;
            this.emailadresa = emailadresa;
            this.brojIndeksa = brojIndeksa;
            this.trenutnaGodinaStudija = trenutnaGodinaStudija;
            this.prosjecnaOcjena = prosjecnaOcjena;
            this.status = status;
            spisakPolozenihIspita = new List<Predmet>();
            spisakNepolozenihIspita = new List<Predmet>();
        }

        public Student(string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, int brojIndeksa, int trenutnaGodinaStudija, double prosjecnaOcjena,Status status)
        {
            this.prezime = prezime;
            this.ime = ime;
            this.datumRodjenja = datumRodjenja;
            this.Adresa = Adresa;
            this.kontaktTelefon = kontaktTelefon;
            this.emailadresa = emailadresa;
            this.brojIndeksa = brojIndeksa;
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
            Adresa.adresaId.ToString(),
            Adresa.ulica,
            Adresa.broj.ToString(),
            Adresa.grad,
            Adresa.drzava,
            kontaktTelefon,
            emailadresa,
            brojIndeksa.ToString(),
            trenutnaGodinaStudija.ToString(),
            prosjecnaOcjena.ToString(),
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            studentId = int.Parse(values[0]);
            prezime = values[1];
            ime = values[2];
            datumRodjenja = DateOnly.Parse(values[3]);
            //Adresa.adresaId = int.Parse(values[4]);
            Adresa.ulica = values[5];
            Adresa.broj = int.Parse(values[6]);
            Adresa.grad = values[7];
            Adresa.drzava = values[8];
            kontaktTelefon = values[9];
            emailadresa = values[10];
            brojIndeksa = int.Parse(values[11]);
            trenutnaGodinaStudija = int.Parse(values[12]);
            prosjecnaOcjena = float.Parse(values[13]);
            if (values[14].Equals("B"))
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
            return $"Student id: {studentId,6} | Prezime: {prezime,21} | Ime: {ime,21} | Datum rodjenja: {datumRodjenja,20} | Adresa {Adresa,30} | Kontakt telefon: {kontaktTelefon,20} | Email adresa {emailadresa,30} | Broj indeksa {brojIndeksa,23} | Trenutna godina studija {trenutnaGodinaStudija,1} | Prosjecna ocjena {prosjecnaOcjena,5} | Status {status,1} |"; 
        }


    }
}
