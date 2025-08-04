using CLI.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Model
{
    public enum Status { B, S };
    public class Student : ISerializable
    {
        public int StudentId { get; set; } //DAO
        public string Prezime { get; set; }
        public string Ime { get; set; }
        public DateOnly DatumRodjenja { get; set; }

        public int AdresaId { get; set; }
        public Adresa Adresa { get; set; }

        public string KontaktTelefon { get; set; }

        public string EmailAdresa { get; set; }

        public int IndeksId { get; set; }
        public Indeks Indeks { get; set; }

        public int TrenutnaGodinaStudija { get; set; }

       

        public double ProsjecnaOcjena { get; set; }


        public Status Status { get; set; }


        public List<OcenaNaIspitu> SpisakPolozenihIspita { get; set; }
        public List<Predmet> SpisakNepolozenihIspita { get; set; }






        public Student()
        {
            SpisakPolozenihIspita = new List<OcenaNaIspitu>();
            SpisakNepolozenihIspita = new List<Predmet>();
        }
        public Student(int studentId, string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, Indeks indeks, int trenutnaGodinaStudija, double prosjecnaOcjena, Status status)
        {
            this.StudentId = studentId;
            this.Prezime = prezime;
            this.Ime = ime;
            this.DatumRodjenja = datumRodjenja;
            this.Adresa = adresa;
            this.KontaktTelefon = kontaktTelefon;
            this.EmailAdresa = emailadresa;
            this.Indeks = indeks;
            this.TrenutnaGodinaStudija = trenutnaGodinaStudija;
            this.ProsjecnaOcjena = prosjecnaOcjena;
            this.Status = status;
            SpisakPolozenihIspita = new List<OcenaNaIspitu>();
            SpisakNepolozenihIspita = new List<Predmet>();
        }

        public Student(string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, Indeks indeks, int trenutnaGodinaStudija, double prosjecnaOcjena, Status status)
        {
            this.Prezime = prezime;
            this.Ime = ime;
            this.DatumRodjenja = datumRodjenja;
            this.Adresa = adresa;
            this.KontaktTelefon = kontaktTelefon;
            this.EmailAdresa = emailadresa;
            this.Indeks = indeks;
            this.TrenutnaGodinaStudija = trenutnaGodinaStudija;
            this.ProsjecnaOcjena = prosjecnaOcjena;
            this.Status = status;
            SpisakPolozenihIspita = new List<OcenaNaIspitu>();
            SpisakNepolozenihIspita = new List<Predmet>();
        }
        public Student(int id,string prezime, string ime, DateOnly datumRodjenja, Adresa adresa, string kontaktTelefon, string emailadresa, Indeks indeks, int trenutnaGodinaStudija, Status status)
        {
            this.StudentId = id;
            this.Prezime = prezime;
            this.Ime = ime;
            this.DatumRodjenja = datumRodjenja;
            this.Adresa = adresa;
            this.KontaktTelefon = kontaktTelefon;
            this.EmailAdresa = emailadresa;
            this.Indeks = indeks;
            this.TrenutnaGodinaStudija = trenutnaGodinaStudija;
            this.Status = status;
            SpisakPolozenihIspita = new List<OcenaNaIspitu>();
            SpisakNepolozenihIspita = new List<Predmet>();
        }


        public string[] ToCSV()
        {

            string[] csvValues =
            {
            StudentId.ToString(),
            Prezime,
            Ime,
            DatumRodjenja.ToString("d/M/yy", CultureInfo.InvariantCulture),
            Adresa.AdresaId.ToString(),
            Adresa.Ulica,
            Adresa.Broj,
            Adresa.Grad,
            Adresa.Drzava,
            KontaktTelefon,
            EmailAdresa,
            Indeks.IndeksId.ToString(),
            Indeks.OznakaSmjera,
            Indeks.BrojUpisa.ToString(),
            Indeks.GodinaUpisa.ToString(),
            TrenutnaGodinaStudija.ToString(),
            (ProsjecnaOcjena = Math.Round(ProsjecnaOcjena, 2)).ToString(), 
            Status.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            StudentId = int.Parse(values[0]);
            Prezime = values[1];
            Ime = values[2];
            DatumRodjenja = DateOnly.ParseExact(values[3], "d/M/yy", CultureInfo.InvariantCulture);
            int id = int.Parse(values[4]);
            string ulica = values[5];
            string broj = values[6];
            string grad = values[7];
            string drzava = values[8];
            Adresa = new Adresa(id, ulica, broj, grad, drzava);

            KontaktTelefon = values[9];
            EmailAdresa = values[10];

            int indeksId = int.Parse(values[11]);
            string oznakaSmjera = values[12];
            int brojUpisa = int.Parse(values[13]);
            int godinaUpisa = int.Parse(values[14]);
            Indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);
            TrenutnaGodinaStudija = int.Parse(values[15]);
            ProsjecnaOcjena = double.Parse(values[16]);
            if (values[17].Equals("B"))
            {
                Status = Status.B;
            }
            else
            {
                Status = Status.S;
            }


        }

        public override string ToString()
        {
            return $"\nStudent id: {StudentId} | Prezime: {Prezime} | Ime: {Ime} | Datum rodjenja: {DatumRodjenja} \nAdresa-->{Adresa} \nKontakt telefon: {KontaktTelefon,10} | Email adresa: {EmailAdresa}  \nIndeks-->  {Indeks} \nTrenutna godina studija: {TrenutnaGodinaStudija,1} | Prosjecna ocjena: {ProsjecnaOcjena,4}  | Status: {Status} | ";
        }

        public Adresa GetAdresa()
        {
            return Adresa;
        }

        public Indeks GetIndeks()
        {
            return Indeks;
        }
    }
}
