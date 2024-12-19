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


namespace GUI.DTO
{
    public class StudentDTO:INotifyPropertyChanged,IDataErrorInfo
    {

        //public string AdresaString
        //{
        //    get
        //    {
        //        return $"{Adresa.AdresaId}, {Adresa.Ulica}, {Adresa.Broj}, {Adresa.Grad}, {Adresa.Drzava}";
        //    }
        //    set
        //    {
        //        var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //        if (parts.Length >= 3)
        //        {
        //            Adresa.AdresaId = int.Parse(parts[0].Trim());
        //            Adresa.Ulica = parts[1].Trim();
        //            Adresa.Broj = parts[2].Trim();
        //            Adresa.Grad = parts[3].Trim();
        //            Adresa.Drzava = parts[4].Trim();
        //        }
        //    }
        //}
        /*
        public string IndeksString
        {
            get 
            {
                return $"{Indeks.OznakaSmjera}, {Indeks.BrojUpisa}, {Indeks.GodinaUpisa}";
            }
            set 
            {
                var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    Indeks.OznakaSmjera = parts[0].Trim();  
                    Indeks.BrojUpisa = int.Parse(parts[1].Trim());
                    Indeks.GodinaUpisa = int.Parse(parts[2].Trim());
                }
            }

        }*/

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
                return oznakaSmjera + brojUpisa + "/" + godinaUpisa;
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
                    OnPropertyChanged("Ïd");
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
        /*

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
        }*/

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


        //private Adresa adresa;
        //public Adresa Adresa
        //{
        //    get { return adresa; }
        //    set
        //    {
        //        if (value != adresa)
        //        {
        //            adresa = value;
        //            OnPropertyChanged("Adresa");
        //        }
        //    }
        //}
        /// <summary>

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



        
        private Regex _imeRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _adresaRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _prezimeRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _idRegex = new Regex("[0-9]+");
        private Regex _kontaktTelefonRegex = new Regex("[+][0-9]{7,15}");
        private Regex _StatusRegex = new Regex("[BS]");
        private Regex _datumRodjenjaRegex = new Regex("[0-9]{1,2}[/][0-9]{1,2}[/][0-9]{4}");
        private Regex _emailRegex = new Regex("[a-zA-Z]+[.][a-zA-Z]+[.][0-9]+[@][a-zA-Z]+[.][a-zA-Z]+");
        private Regex _BrojRegex = new Regex("[1-9][0-9]*[A-Za-z]*");
        private Regex _oznakaSmjeraRegex = new Regex("[A-Z]{2}");
        //private Regex _intRegex = new Regex("[1-9][0-9]+");
        private Regex _godStudijaRegex=new Regex("^[1-4]$");

        public string Error => null;
        
        public string this[string columnName]
        {
            get
            {
                
                if (columnName == "Ime")
                {

                    if (string.IsNullOrEmpty(Ime))
                    {

                        return "Ime ne sme biti prazno";

                    }

                    Match match = _imeRegex.Match(Ime);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo.";

                    }


                }

                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                    {

                        return "Prezime ne sme biti prazno";

                    }
                    Match match = _prezimeRegex.Match(Prezime);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo.";

                    }
                }

                else if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                    {

                        return "Ulica ne sme biti prazna";

                    }

                    Match match = _adresaRegex.Match(Ulica);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo.";

                    }
                }
                else if (columnName == "Broj")
                {
                    if (string.IsNullOrEmpty(Broj))
                    {

                        return "Broj ne sme biti prazno";

                    }
                    Match match = _BrojRegex.Match(Broj);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo.";

                    }
                }
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                    {

                        return "Grad ne sme biti prazan";

                    }

                    Match match = _adresaRegex.Match(Grad);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo";

                    }

                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                    {

                        return "Drzava ne sme biti prazno";

                    }

                    Match match = _adresaRegex.Match(Drzava);
                    if (!match.Success)
                    {

                        return "Format nije dobar. Pokusaj ponovo. ";

                    }

                }
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(kontaktTelefon))
                    {

                        return "Broj telefona ne sme biti prazan";

                    }

                    Match match = _kontaktTelefonRegex.Match(kontaktTelefon);
                    if (!match.Success)
                    {

                        return "Broj zapocinje + , naprimjer : +38766...";


                    }

                }
                else if (columnName == "EmailAdresa")
                {
                    if (string.IsNullOrEmpty(EmailAdresa))
                    {

                        return "Email ne sme biti prazno";

                    }


                    Match match = _emailRegex.Match(EmailAdresa);
                    if (!match.Success)
                    {

                        return "Email je napisan kao prezime.smjer.brojupisa@nesto.nesto";

                    }

                }
                else if (columnName == "Id")
                {

                    Match match = _idRegex.Match(Id.ToString());
                    if (!match.Success)
                        return "Id must be in format of nine numbers ";
                }
                else if (columnName == "ProsjecnaOcjena")
                {
                    Match match = _idRegex.Match(ProsjecnaOcjena.ToString());
                    if (!match.Success)
                        return "Average must be in format of number";
                }
                else if (columnName == "GodinaUpisa")
                {
                    if (GodinaUpisa == 0)
                    {

                        return "Godina upisa ne sme biti prazno";
                    }


                    Match match = _idRegex.Match(GodinaUpisa.ToString());
                    if (!match.Success)
                    {

                        return "Godina mora biti u formatu broja";

                    }
                }
                else if (columnName == "Status")
                {
                    if (string.IsNullOrEmpty(Status.ToString()))
                    {
                        
                            return "Status ne sme biti prazan";
                       
                    }

                    Match match = _StatusRegex.Match(Status.ToString());
                    if (!match.Success)
                        return "Status must be 'B' or 'S'";
                

            }

                else if (columnName == "OznakaSmjera")
                {
                    if (string.IsNullOrEmpty(OznakaSmjera))
                    {

                        return "Oznaka smera je obavezna";

                    }


                    Match match = _oznakaSmjeraRegex.Match(OznakaSmjera);
                    if (!match.Success)
                    {

                        return "Smer je u formatu 2 velika slova";

                    }
                }
                else if (columnName == "BrojUpisa")
                {
                    if (BrojUpisa == 0)
                    {

                        return "BrojUpisa ne sme biti prazno";
                    }


                    Match match = _idRegex.Match(BrojUpisa.ToString());
                    if (!match.Success)
                    {

                        return "Broj upisa mora biti u formatu broja";

                    }
                }
                else if (columnName == "TrenutnaGodinaStudija")
                {
                    if (TrenutnaGodinaStudija == 0)
                    {

                        return "Godina studija ne sme biti prazno";
                    }


                    Match match = _godStudijaRegex.Match(TrenutnaGodinaStudija.ToString());
                    if (!match.Success)
                    {

                        return "Godina mora biti u formatu broja[1-4]";

                    }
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
        public Student ToStudent()
        {
           // Adresa adresa = new Adresa(ulica, broj, grad, drzava);
            Indeks indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);
            Adresa adresa = new Adresa(adresaId, ulica, broj, grad, drzava);
           
            
           Student student= new Student(id,prezime,ime,datumRodjenja,adresa,kontaktTelefon,emailAdresa,indeks,trenutnaGodinaStudija,prosjecnaOcjena,status);
            return student;
        }

        public StudentDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        /*
        public StudentDTO(Student student)
        {
            Id = student.StudentId;
            Ime = student.Ime;
            Prezime = student.Prezime;
            DatumRodjenja = student.DatumRodjenja.ToDateTime(TimeOnly.MinValue); 
            KontaktTelefon = student.KontaktTelefon;
            emailAdresa = student.EmailAdresa;
            indeks = student.Indeks;
            trenutnaGodinaStudija = student.TrenutnaGodinaStudija;
            adresa = student.Adresa;

            status = student.Status;
            IndeksString = student.Indeks.OznakaSmjera + "-" + student.Indeks.BrojUpisa + "-" + student.Indeks.GodinaUpisa;
            
        }*/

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
            printIndex = indeks.OznakaSmjera + indeks.BrojUpisa + "/" + indeks.GodinaUpisa;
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
