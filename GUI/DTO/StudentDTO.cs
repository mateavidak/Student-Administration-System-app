using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Reflection;

namespace GUI.DTO
{
    public class StudentDTO:INotifyPropertyChanged
    {

        public int Id { get; set; }

        private string prezime;
        public string Prezime
        {
            get
            {
                return prezime;
            }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private string ime;
        public string Ime
        {
            get
            {
                return ime;
            }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");

                }

            }
        }


        private DateOnly datumRodjenja;

  
        public DateOnly DatumRodjenja
        {
            get
            {
                return datumRodjenja;
            }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");

                }
            }
        }

        private string kontaktTelefon;
        public string KontaktTelefon
        {
            get
            {
                return kontaktTelefon;
            }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string emailAdresa;
        public string EmailAdresa
        {
            get
            {
                return emailAdresa;
            }
            set
            {
                if (value != emailAdresa)
                {
                    emailAdresa = value;
                    OnPropertyChanged("EmailAdresa");
                }
            }
        }


        private int trenutnaGodinaStudija;
        public int TrenutnaGodinaStudija
        {
            get
            {
                return trenutnaGodinaStudija;
            }
            set
            {
                if (value != trenutnaGodinaStudija)
                {
                    trenutnaGodinaStudija = value;
                    OnPropertyChanged("TrenutnaGodinaStudija");
                }
            }
        }
        private Status status;
        public Status Status
        {
            get
            {
                return status;

            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }



        }

        public double prosjecnaOcjena;

        public double ProsjecnaOcjena
        {

            get
            {
                return prosjecnaOcjena;

            }

            set
            {
                if (value != prosjecnaOcjena)
                {
                    prosjecnaOcjena = value;
                    OnPropertyChanged("ProsjecnaOcjena");
                }
            }



        }


        private Adresa adresa;
        public Adresa Adresa
        {
            get { return adresa; }
            set
            {
                if (value != adresa)
                {
                    adresa = value;
                    OnPropertyChanged("Adresa");
                }
            }
        }

        private Indeks indeks;
        public Indeks Indeks
        {
            get { return indeks; }
            set
            {
                if (value != indeks)
                {
                    indeks = value;
                    OnPropertyChanged("Indeks");
                }
            }
        }

        public Student ToStudent()
        {
            return new Student(prezime,ime,datumRodjenja,adresa,kontaktTelefon,emailAdresa,indeks,trenutnaGodinaStudija,prosjecnaOcjena,status);
        }

        public StudentDTO()
        {
            Adresa = new Adresa();
            Indeks = new Indeks();
            //liste
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public StudentDTO(Student student)
        {
            Id = student.StudentId;
            Ime = student.Ime;
            Prezime = student.Prezime;
            DatumRodjenja = student.DatumRodjenja;
            KontaktTelefon = student.KontaktTelefon;
            emailAdresa = student.EmailAdresa;
            indeks = student.Indeks;
            trenutnaGodinaStudija = student.TrenutnaGodinaStudija;
            adresa = student.Adresa;

            status = student.Status;
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
