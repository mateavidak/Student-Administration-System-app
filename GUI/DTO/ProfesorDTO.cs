using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CLI.Model;
using System.Text.RegularExpressions;
using System.Reflection;
using System.IO;
using System.Net;
using System.Xml.Linq;
using CLI.DAO;

namespace GUI.DTO
{
    public class ProfesorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int ProfId { get; set; }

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

        private int katedraID;

        public int KatedraID
        {
            get
            {
                return katedraID;
            }
            set
            {
                if (katedraID != value)
                {
                    katedraID = value;
                    OnPropertyChanged("KatedraID");
                }
            }
        }
        private int adresaId;
        public int AdresaId
        {
            get
            {
                return adresaId;
            }
            set
            {
                if (value != adresaId)
                {
                    adresaId = value;
                    OnPropertyChanged("AdresaId");
                }
            }
        }
        private string ulica;
        public string Ulica
        {
            get
            {
                return ulica;
            }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }
        private string broj;
        public string Broj
        {
            get
            {
                return broj;
            }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }
        private string grad;
        public string Grad
        {
            get
            {
                return grad;
            }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }
        private string drzava;
        public string Drzava
        {
            get
            {
                return drzava;
            }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }



        public string Error => null;

        private Regex _ImeRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");

        private Regex _AdresaRegex = new Regex("[A-Za-z]+");

        private Regex _BrojRegex = new Regex("[0-9]+");


        private Regex _TelefonRegex = new Regex("[+][0-9]{7,15}");

        private Regex _EmailRegex = new Regex("[a-zA-Z]+[.][a-zA-Z]+[@][a-zA-Z]+[.][a-zA-Z]+");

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
                else if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                        return "Ulica is required";

                    Match match = _AdresaRegex.Match(Ulica);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Broj")
                {
                    if (string.IsNullOrEmpty(Broj))
                        return "Broj is required";

                    Match match = _BrojRegex.Match(Broj);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                        return "Grad is required";

                    Match match = _AdresaRegex.Match(Grad);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                        return "Drzava is required";

                    Match match = _AdresaRegex.Match(Drzava);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }

                else if (columnName == "Telefon")
                {

                    if (string.IsNullOrEmpty(Telefon))
                        return "Telephone is required";

                    Match match = _TelefonRegex.Match(Telefon);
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

                else if (columnName == "BrojLicneKarte")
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
                        return "Zvanje is required";
                    Match match = _ZvanjeRegex.Match(Zvanje);
                    if (!match.Success)
                        return "Format not good. Try again";
                }

                else if (columnName == "GodineStaza")
                {

                    if (GodineStaza < 0)
                        return "Work years must be non-negative ";


                }

                return null;
            }

        }


        private readonly string[] _validatedProperties = { "Prezime", "Ime", "Ulica", "Broj", "Grad", "Drzava", "Telefon", "Email", "Broj licne karte", "Godine staza", "KatedraID" };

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

        public string imePrezime { get; set; }


        public Profesor ToProfesor()
        {
            Adresa adresa = new Adresa( adresaId, ulica, broj, grad, drzava);
            return new Profesor(ProfId, prezime, ime, datumRodjenja, adresa, telefon, email, brojLicneKarte, zvanje, godineStaza, KatedraID); 
        }

        public Adresa ToAdresa()
        {
            return new Adresa(adresaId, ulica, broj, grad, drzava);

        }
        public ProfesorDTO()
        {

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ProfesorDTO(Profesor profesor, Adresa adresa)
        {
            ProfId = profesor.ProfId;
            Prezime = profesor.Prezime;
            Ime = profesor.Ime;
            DatumRodjenja = profesor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            adresa = profesor.Adresa;

            adresaId = adresa.AdresaId;
            ulica = adresa.Ulica;
            broj = adresa.Broj;
            grad = adresa.Grad;
            drzava = adresa.Drzava;
            telefon = profesor.Telefon;
            Email = profesor.Email;
            brojLicneKarte = profesor.BrojLicneKarte;
            zvanje = profesor.Zvanje;
            GodineStaza = profesor.GodineStaza;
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
