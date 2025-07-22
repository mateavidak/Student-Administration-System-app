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
using GUI.Localization;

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

        public List<PredmetDTO> PredmetiPredaje { get; set; } = new();


        private string GetValidationMessage(string keySr, string keyEn)
        {
            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                return keySr;
            else
                return keyEn;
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
                switch (columnName)
                {
                    case "Prezime":
                        if (string.IsNullOrEmpty(Prezime))
                            return GetValidationMessage("Prezime je obavezno", "Surname is required");

                        if (!_ImeRegex.IsMatch(Prezime))
                            return GetValidationMessage("Format prezimena nije dobar. Pokušajte ponovo", "Surname format not good. Try again");
                        break;

                    case "Ime":
                        if (string.IsNullOrEmpty(Ime))
                            return GetValidationMessage("Ime je obavezno", "Name is required");

                        if (!_ImeRegex.IsMatch(Ime))
                            return GetValidationMessage("Format imena nije dobar. Pokušajte ponovo", "Name format not good. Try again");
                        break;

                    case "Ulica":
                        if (string.IsNullOrEmpty(Ulica))
                            return GetValidationMessage("Ulica je obavezna", "Street is required");

                        if (!_AdresaRegex.IsMatch(Ulica))
                            return GetValidationMessage("Format ulice nije dobar. Pokušajte ponovo", "Street format not good. Try again");
                        break;

                    case "Broj":
                        if (string.IsNullOrEmpty(Broj))
                            return GetValidationMessage("Broj je obavezan", "Number is required");

                        if (!_BrojRegex.IsMatch(Broj))
                            return GetValidationMessage("Format broja nije dobar. Pokušajte ponovo", "Number format not good. Try again");
                        break;

                    case "Grad":
                        if (string.IsNullOrEmpty(Grad))
                            return GetValidationMessage("Grad je obavezan", "City is required");

                        if (!_AdresaRegex.IsMatch(Grad))
                            return GetValidationMessage("Format grada nije dobar. Pokušajte ponovo", "City format not good. Try again");
                        break;

                    case "Drzava":
                        if (string.IsNullOrEmpty(Drzava))
                            return GetValidationMessage("Država je obavezna", "Country is required");

                        if (!_AdresaRegex.IsMatch(Drzava))
                            return GetValidationMessage("Format države nije dobar. Pokušajte ponovo", "Country format not good. Try again");
                        break;

                    case "Telefon":
                        if (string.IsNullOrEmpty(Telefon))
                            return GetValidationMessage("Telefon je obavezan", "Telephone is required");

                        if (!_TelefonRegex.IsMatch(Telefon))
                            return GetValidationMessage("Format telefona nije dobar. Pokušajte ponovo", "Telephone format not good. Try again");
                        break;

                    case "Email":
                        if (string.IsNullOrEmpty(Email))
                            return GetValidationMessage("Email je obavezan", "Email is required");

                        if (!_EmailRegex.IsMatch(Email))
                            return GetValidationMessage("Format email adrese nije dobar. Pokušajte ponovo", "Email format not good. Try again");
                        break;

                    case "BrojLicneKarte":
                        if (string.IsNullOrEmpty(BrojLicneKarte))
                            return GetValidationMessage("Broj lične karte je obavezan", "ID number is required");

                        if (!_BrojRegex.IsMatch(BrojLicneKarte))
                            return GetValidationMessage("Format broja lične karte nije dobar. Pokušajte ponovo", "ID number format not good. Try again");
                        break;

                    case "Zvanje":
                        if (string.IsNullOrEmpty(Zvanje))
                            return GetValidationMessage("Zvanje je obavezno", "Title is required");

                        if (!_ZvanjeRegex.IsMatch(Zvanje))
                            return GetValidationMessage("Format zvanja nije dobar. Pokušajte ponovo", "Title format not good. Try again");
                        break;

                    case "GodineStaza":
                        if (GodineStaza < 0)
                            return GetValidationMessage("Godine staža moraju biti nenegativne", "Work years must be non-negative");
                        break;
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
            PredmetiPredaje = profesor.PredmetiPredaje?
                .Select(p => new PredmetDTO(p)).ToList() ?? new List<PredmetDTO>();
        }

        public ProfesorDTO Clone()
        {
            return new ProfesorDTO
            {
                ProfId = this.ProfId,
                Prezime = this.Prezime,
                Ime = this.Ime,
                DatumRodjenja = this.DatumRodjenja,
                adresaId = this.adresaId,
                ulica = this.ulica,
                broj = this.broj,
                grad = this.grad,
                drzava = this.drzava,
                telefon = this.telefon,
                Email = this.Email,
                brojLicneKarte = this.brojLicneKarte,
                zvanje = this.zvanje,
                GodineStaza = this.GodineStaza,
                PredmetiPredaje = new List<PredmetDTO>(this.PredmetiPredaje)

            };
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
