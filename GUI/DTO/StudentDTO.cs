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
        /// <summary>



        private string ulica;

        public string Ulica
        {
            get { return ulica; }

            set
            {
                if (ulica != value)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private int broj;

        public int Broj
        {
            get { return broj; }

            set
            {
                if (broj != value)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad;

        public string Grad
        {
            get { return grad; }

            set
            {
                if (grad != value)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }


        private string drzava;

        public string Drzava
        {
            get { return drzava; }

            set
            {
                if (drzava != value)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }
        /// </summary>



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
            Adresa = new Adresa(ulica,broj,grad,drzava);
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

        public StudentDTO(Student student,Adresa adresa)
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
