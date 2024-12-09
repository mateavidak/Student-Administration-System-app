using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
//using System.Runtime.CompilerServices;
using CLI.Model;
using System.Text.RegularExpressions;
using System.Reflection;

namespace GUI.DTO
{
    public class ProfesorDTO : INotifyPropertyChanged
    {

        public string AdresaString
        {
            get
            {
                return $"{Adresa.Ulica}, {Adresa.Broj}, {Adresa.Grad}, {Adresa.Drzava}";
            }
            set
            {
                var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    Adresa.Ulica = parts[0].Trim();
                    Adresa.Broj = int.Parse(parts[1].Trim());
                    Adresa.Grad = parts[2].Trim();
                    Adresa.Drzava = parts[3].Trim();
                }
            }
        }
        public int ProfId {  get; set; }

        private string prezime;

        public string Prezime
        {
            get { return prezime; }

            set
            {
                if (prezime != value)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private string ime;
        public string Ime
        {

            get { return ime; }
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
        public DateTime DatumRodjenja
        {
            get
            {
                if (datumRodjenja == DateOnly.MinValue)
                {
                    return DateTime.Now;
                }
                return datumRodjenja.ToDateTime(TimeOnly.MinValue);
            }
            set
            {
                if (value != datumRodjenja.ToDateTime(TimeOnly.MinValue))
                {
                    datumRodjenja = DateOnly.FromDateTime(value);
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string telefon;
        public string Telefon
        {
            get
            {
                return telefon;
            }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }
        private string email;
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (email != value)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }
        private string brojLicneKarte;
        public string BrojLicneKarte
        {
            get
            {
                return brojLicneKarte;
            }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }

        }
        private string zvanje;
        public string Zvanje

        {
            get
            {
                return zvanje;

            }
            set
            {
                if (zvanje != value)
                {
                    zvanje = value;
                    OnPropertyChanged("Zvanje");
                }
            }

        }
        private int godineStaza;

        public int GodineStaza
        {
            get
            {
                return godineStaza;
            }
            set
            {
                if (godineStaza != value)
                {
                    godineStaza = value;
                    OnPropertyChanged("GodineStaza");
                }
            }
        }
        private Adresa adresa;

        public Adresa Adresa
        {
            get
            {
                return adresa;
            }
            set
            {
                if (adresa != value)
                {
                    adresa = value;
                    OnPropertyChanged("Adresa");
                }
            }
        }

       

        public string Error => null;

        private Regex _ImeRegex = new Regex("[A - Za - z]+");

        private Regex _BrojRegex = new Regex("[0-9]+");
        private Regex _AdresaRegex = new Regex("[A-Za-z]+[0-9]+[A-Za-z]+");

        private Regex _DatumRegex = new Regex("[0-9]{1,2}[.][0-9]{1,2}[.][0-9]{4}[.]");


        private Regex _EmailRegex = new Regex("[a-zA-Z]+[.][a-zA-Z]+[.][0-9]+[.][0-9]+[@][a-zA-Z]+[.][a-zA-Z]+");
        

        private Regex _TelefonIdRegex = new Regex("[0-9]+");


        private Regex _ZvanjeRegex = new Regex("Redovan|Vanredan");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return "Surname is required";

                    Match match = _ImeRegex.Match(Prezime);
                    if (!match.Success)
                        return "Format not good. Try again";

                }
                else if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return "Name is required";

                    Match match = _ImeRegex.Match(Ime);
                    if (!match.Success)
                        return "Format not good. Try again";


                }
                //regex???
                else if (columnName == "Datum rodjenja")
                {
                    if (string.IsNullOrEmpty(datumRodjenja.ToString()))
                        return "Date is required ";




                }
                else if (columnName == "Telefon")
                {

                    if (string.IsNullOrEmpty(Telefon))
                        return "Telephone is required";

                    Match match = _BrojRegex.Match(Telefon);
                    if (!match.Success)
                        return "Format not good. Try again";


                }

                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return "Email is required";
                    Match match = _EmailRegex.Match(Email);
                    if (!match.Success)
                        return "Format not good. Try again";
                }

                else if (columnName == "Broj licne karte")
                {
                    if (string.IsNullOrEmpty(BrojLicneKarte))
                        return "ID number is required";
                    Match match = _BrojRegex.Match(BrojLicneKarte);
                    if (!match.Success)
                        return "Format not good. Try again";
                }

                else if (columnName == "Zvanje")
                {
                    if (string.IsNullOrEmpty(Zvanje))
                        return "Degree is required";
                    Match match = _ZvanjeRegex.Match(Zvanje);
                    if (!match.Success)
                        return "Format not good. Try again";
                }

                else if (columnName == "Godine staza")
                {

                    if (GodineStaza < 0)
                        return "Work years must be non-negative ";


                }

                return null;
            }

        }


        private readonly string[] _validatedProperties = { "Prezime", "Ime", "Datum rodjenja", "Adresa", "Telefon", "Email", "Broj licne karte", "Zvanje", "Godine staza" };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                    {

                        return false;
                    }
                }
                return true;

            }
        }


        public Profesor ToProfesor()
        {
            return new Profesor(prezime, ime, datumRodjenja, adresa, telefon, email, brojLicneKarte, zvanje, godineStaza);
        }

        public ProfesorDTO() {
            adresa = new Adresa();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ProfesorDTO(Profesor profesor)
        {
            ProfId = profesor.ProfId;
            prezime = profesor.Prezime;
            ime = profesor.Ime;
            DatumRodjenja = profesor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            adresa = profesor.Adresa;
            telefon = profesor.Telefon;
            email = profesor.Email;
            brojLicneKarte = profesor.BrojLicneKarte;
            zvanje = profesor.Zvanje;
            godineStaza = profesor.GodineStaza;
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
