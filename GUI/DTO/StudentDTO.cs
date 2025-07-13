using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Reflection;
using System.Text.RegularExpressions;
using System.IO;
using System.Xml.Linq;
using GUI.DTO;
using CLI.DAO;
using System.Diagnostics.Contracts;
using CLI.Controller;
using GUI.Localization;

namespace GUI.DTO
{
    public class StudentDTO:INotifyPropertyChanged,IDataErrorInfo
    {


        private List<OceneNaIspituDTO> spisakPolozenihIspita = new List<OceneNaIspituDTO>();
        public List<OceneNaIspituDTO> SpisakPolozenihIspita
        {
            get => spisakPolozenihIspita;
            set
            {
                if (spisakPolozenihIspita != value)
                {
                    spisakPolozenihIspita = value;
                    OnPropertyChanged(nameof(SpisakPolozenihIspita));
                    OnPropertyChanged(nameof(ProsjecnaOcjena));
                    OnPropertyChanged("ProsjecnaOcjena");

                }
            }
        }
        public List<PredmetDTO> SpisakNepolozenihIspita { get; set; } = new();


        public string oznakaSmjera;
        public String OznakaSmjera
        {
            get
            {
                return oznakaSmjera;
            }
            set
            {
                if (oznakaSmjera != value)
                {
                    oznakaSmjera = value;
                    OnPropertyChanged("OznakaSmjera");
                }
            }
        }

        public int brojUpisa;

        public int BrojUpisa
        {
            get
            {
                return brojUpisa;
            }
            set
            {
                if (brojUpisa != value)
                {
                    brojUpisa = value;
                    OnPropertyChanged("BrojUpisa");
                }
            }
        }

        public int godinaUpisa;

        public int GodinaUpisa
        {
            get
            {
                return godinaUpisa;
            }
            set
            {
                if (godinaUpisa != value)
                {
                    godinaUpisa = value;
                    OnPropertyChanged("GodinaUpisa");
                }
            }
        }

        public int indeksId;

        public int IndeksId
        {
            get
            {
                return indeksId;
            }
            set
            {
                if (indeksId != value)
                {
                    indeksId = value;
                    OnPropertyChanged("IndeksId");
                }
            }
        }


        public String printIndex;

        public String PrintIndex
        {
            get
            {
                return oznakaSmjera +"-"+ brojUpisa + "/" + godinaUpisa;
            }
            set
            {
                if (value != printIndex)
                {
                    printIndex = value;
                    OnPropertyChanged("PrintIndex");
                }
            }
        }


        private int id;
        public int Id { 
            get
            {
                return id;
            }
            set
            {
                if (value != id)
                {
                    id = value;
                    OnPropertyChanged("Id");
                }
            }
        }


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

        public OceneNaIspituController kontroler;

        public OcenaNaIspituDAO ocenaNaIspituDAO;

        public double prosjecnaOcjena;

        public double ProsjecnaOcjena
        {

            get
            {
                kontroler = new OceneNaIspituController();
                double zbir = 0;
                int brojOcjena = 0;
                foreach (OcenaNaIspitu g in kontroler.GetOcjeneByStudentId(id))
                {
                    zbir +=(int) g.Ocjene;
                    brojOcjena++;
                }
                if (zbir == 0)
                {
                    return 5.0;
                }
                return zbir / brojOcjena;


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



        private int adresaId;

        public int AdresaId
        {
            get { return adresaId; }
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

        private string broj;

        public string Broj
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


        private string GetValidationMessage(string keySr, string keyEn)
        {
            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                return keySr;
            else
                return keyEn;
        }


        private Regex _imeRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _adresaRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _prezimeRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _idRegex = new Regex("[0-9]+");
        private Regex _kontaktTelefonRegex = new Regex("[+][0-9]{7,15}");
        private Regex _StatusRegex = new Regex("[BS]");
        private Regex _datumRodjenjaRegex = new Regex("[0-9]{1,2}[/][0-9]{1,2}[/][0-9]{4}");
        private Regex _emailRegex = new Regex("[a-zA-Z]+[.][a-zA-Z]+[.][0-9]+[.][0-9]+[@][uns.ac.rs]");
        private Regex _BrojRegex = new Regex("[1-9][0-9]*[A-Za-z]*");
        private Regex _oznakaSmjeraRegex = new Regex("[A-Z]{2}");
        private Regex _godStudijaRegex=new Regex("^[1-4]$");

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return GetValidationMessage("Ime ne sme biti prazno", "Name cannot be empty");

                    Match match = _imeRegex.Match(Ime);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return GetValidationMessage("Prezime ne sme biti prazno", "Surname cannot be empty");

                    Match match = _prezimeRegex.Match(Prezime);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                        return GetValidationMessage("Ulica ne sme biti prazna", "Street cannot be empty");

                    Match match = _adresaRegex.Match(Ulica);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "Broj")
                {
                    if (string.IsNullOrEmpty(Broj))
                        return GetValidationMessage("Broj ne sme biti prazno", "Number cannot be empty");

                    Match match = _BrojRegex.Match(Broj);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                        return GetValidationMessage("Grad ne sme biti prazan", "City cannot be empty");

                    Match match = _adresaRegex.Match(Grad);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                        return GetValidationMessage("Država ne sme biti prazna", "Country cannot be empty");

                    Match match = _adresaRegex.Match(Drzava);
                    if (!match.Success)
                        return GetValidationMessage("Format nije dobar. Pokušaj ponovo.", "Invalid format. Please try again.");
                }
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(kontaktTelefon))
                        return GetValidationMessage("Broj telefona ne sme biti prazan", "Phone number cannot be empty");

                    Match match = _kontaktTelefonRegex.Match(kontaktTelefon);
                    if (!match.Success)
                        return GetValidationMessage("Broj počinje sa +, na primer: +38766...", "Phone number must start with +, e.g.: +38766...");
                }
                else if (columnName == "EmailAdresa")
                {
                    if (string.IsNullOrEmpty(EmailAdresa))
                        return GetValidationMessage("Email ne sme biti prazan", "Email cannot be empty");

                    Match match = _emailRegex.Match(EmailAdresa);
                    if (!match.Success)
                        return GetValidationMessage("Email je u formatu prezime.smjer.brojupisa.godinaupisa@uns.ac.rs",
                                                    "Email must be in format surname.department.registrationnumber.year@uns.ac.rs");
                }
                else if (columnName == "Id")
                {
                    Match match = _idRegex.Match(Id.ToString());
                    if (!match.Success)
                        return GetValidationMessage("Id mora biti u formatu devet cifara", "Id must be in format of nine digits");
                }
                else if (columnName == "GodinaUpisa")
                {
                    if (GodinaUpisa == 0)
                        return GetValidationMessage("Godina upisa ne sme biti prazna", "Year of enrollment cannot be empty");

                    Match match = _idRegex.Match(GodinaUpisa.ToString());
                    if (!match.Success)
                        return GetValidationMessage("Godina mora biti broj", "Year must be a number");
                }
                else if (columnName == "Status")
                {
                    if (string.IsNullOrEmpty(Status.ToString()))
                        return GetValidationMessage("Status ne sme biti prazan", "Status cannot be empty");

                    Match match = _StatusRegex.Match(Status.ToString());
                    if (!match.Success)
                        return GetValidationMessage("Status mora biti 'B' ili 'S'", "Status must be 'B' or 'S'");
                }
                else if (columnName == "OznakaSmjera")
                {
                    if (string.IsNullOrEmpty(OznakaSmjera))
                        return GetValidationMessage("Oznaka smera je obavezna", "Department code is required");

                    Match match = _oznakaSmjeraRegex.Match(OznakaSmjera);
                    if (!match.Success)
                        return GetValidationMessage("Smer je u formatu dva velika slova", "Department code must be two uppercase letters");
                }
                else if (columnName == "BrojUpisa")
                {
                    Match match = _idRegex.Match(BrojUpisa.ToString());
                    if (!match.Success)
                        return GetValidationMessage("Broj upisa mora biti broj", "Registration number must be a number");
                }
                else if (columnName == "TrenutnaGodinaStudija")
                {
                    if (TrenutnaGodinaStudija == 0)
                        return GetValidationMessage("Godina studija ne sme biti prazna", "Year of study cannot be empty");

                    Match match = _godStudijaRegex.Match(TrenutnaGodinaStudija.ToString());
                    if (!match.Success)
                        return GetValidationMessage("Godina mora biti broj od 1 do 4", "Year of study must be a number from 1 to 4");
                }

                return null;
            }
        }


        private readonly string[] _validatedProperties = {"Id","Ime", "Prezime","DatumRodjenja", "Ulica", "Broj", "Grad", "Drzava",
                                                           "KontaktTelefon", "EmailAdresa", "Id", "ProsjecnaOcjena",  "GodinaUpisa", "Status",
                                                          "OznakaSmjera", "BrojUpisa", "IndeksId"};
        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
                }
                return true;

            }
        }
        public string PredmetiKodProfesora { get; set; }

        public Student ToStudent()
        {
            Indeks indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);
            Adresa adresa = new Adresa(adresaId, ulica, broj, grad, drzava);
           
            
           Student student= new Student(id,prezime,ime,datumRodjenja,adresa,kontaktTelefon,emailAdresa,indeks,trenutnaGodinaStudija,prosjecnaOcjena,status);
            student.SpisakPolozenihIspita = SpisakPolozenihIspita?.Select(dto => dto.ToOcenaNaIspitu()).ToList() ?? new();
            student.SpisakNepolozenihIspita = SpisakNepolozenihIspita?.Select(dto => dto.ToPredmet()).ToList() ?? new();
            return student;
        }

        public StudentDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public StudentDTO Clone()
        {
            return new StudentDTO
            {
                Id = this.Id,
                Ime = this.Ime,
                Prezime = this.Prezime,
                EmailAdresa = this.EmailAdresa,
                DatumRodjenja = this.DatumRodjenja,
                KontaktTelefon = this.KontaktTelefon,
                TrenutnaGodinaStudija = this.TrenutnaGodinaStudija,
                AdresaId = this.AdresaId,
                Ulica = this.Ulica,
                Broj = this.Broj,
                Grad = this.Grad,
                Drzava = this.Drzava,
                IndeksId = this.IndeksId,
                OznakaSmjera = this.OznakaSmjera,
                BrojUpisa = this.BrojUpisa,
                GodinaUpisa = this.GodinaUpisa,
                Status = this.Status,
                ProsjecnaOcjena = this.ProsjecnaOcjena,
                SpisakPolozenihIspita = new List<OceneNaIspituDTO>(this.SpisakPolozenihIspita),
                SpisakNepolozenihIspita = new List<PredmetDTO>(this.SpisakNepolozenihIspita)
            };
        }

        public StudentDTO(Student student,Indeks indeks,Adresa adresa)
        {
            Id = student.StudentId;
            ime = student.Ime;
            Prezime = student.Prezime;
            DatumRodjenja = student.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            KontaktTelefon = student.KontaktTelefon;
            emailAdresa = student.EmailAdresa;
            indeks = student.Indeks;
            trenutnaGodinaStudija = student.TrenutnaGodinaStudija;
            adresa = student.Adresa;
            prosjecnaOcjena = student.ProsjecnaOcjena;

            status = student.Status;

            adresaId = adresa.AdresaId;
            ulica = adresa.Ulica;
            grad = adresa.Grad;
            drzava = adresa.Drzava;
            broj = adresa.Broj;

            indeksId = indeks.IndeksId;
            oznakaSmjera = indeks.OznakaSmjera;
            brojUpisa = indeks.BrojUpisa;
            godinaUpisa = indeks.GodinaUpisa;
            printIndex = indeks.OznakaSmjera +"-"+ indeks.BrojUpisa + "/" + indeks.GodinaUpisa;
            SpisakPolozenihIspita = student.SpisakPolozenihIspita?
                 .Select(p => new OceneNaIspituDTO(p)).ToList() ?? new List<OceneNaIspituDTO>();

            SpisakNepolozenihIspita = student.SpisakNepolozenihIspita?
                .Select(p => new PredmetDTO(p)).ToList() ?? new List<PredmetDTO>();


        }


        public Indeks ToIndeks()
        {
            return new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);
        }

        public Adresa ToAdresa()
        {
            return new Adresa(adresaId, ulica, broj, grad, drzava);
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
