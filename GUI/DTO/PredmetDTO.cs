using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Reflection;

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged, IDataErrorInfo
    {

        /*
        public string ProfIdString
             { get
            {
                return $"{Profesor.ProfId}";
            }
            
            set
            {
                Profesor.ProfId = int.Parse(value);
            }
        }  */

       /* public string ProfesorString
        {
            get
            {
                return $"{Profesor.ProfId},{Profesor.Prezime}, {Profesor.Ime}, {Profesor.DatumRodjenja}, {Profesor.Adresa.Ulica}, {Profesor.Adresa.Broj}, {Profesor.Adresa.Grad}, {Profesor.Adresa.Drzava}, {Profesor.Telefon}, {Profesor.Email}, {Profesor.BrojLicneKarte}, {Profesor.Zvanje}, {Profesor.GodineStaza} ";

            }
            set
            {
                var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 11)
                {
                    Profesor.ProfId = int.Parse(parts[0].Trim());
                    Profesor.Prezime = parts[1].Trim();
                    Profesor.Ime = parts[2].Trim();
                    Profesor.DatumRodjenja = DateOnly.Parse(parts[3].Trim());
                    Profesor.Adresa.Ulica = parts[4].Trim();
                    Profesor.Adresa.Broj = parts[5].Trim();
                    Profesor.Adresa.Grad = parts[6].Trim();
                    Profesor.Adresa.Drzava = parts[7].Trim();
                    Profesor.Telefon = parts[8].Trim();
                    Profesor.Email = parts[9].Trim();
                    Profesor.BrojLicneKarte = parts[10].Trim();
                    Profesor.Zvanje = parts[11].Trim();
                    Profesor.GodineStaza = int.Parse(parts[12].Trim());
                }*/
              /*  if (parts.Length >= 2) 
                {
                    Profesor.Prezime = parts[0].Trim();
                    Profesor.Ime = parts[1].Trim();
                    OnPropertyChanged("ProfesorString");
                }*/
           // }
        //}        
        public int PredmetId { get; set; }

        private string sifra;

        public string Sifra
        {
            get { return sifra; }

            set
            {
                if (sifra != value)
                {
                    sifra = value;
                    OnPropertyChanged("Sifra");
                }
            }
        }

        private string naziv;

        public string Naziv
        {
            get { return naziv; }

            set
            {
                if (naziv != value)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private Semestar semestar;

        public Semestar Semestar
        {
            get { return semestar; }

            set
            {
                if (semestar != value)
                {
                    semestar = value;
                    OnPropertyChanged("Semestar");
                }
            }
        }

        private int godIzvodjenja;

        public int GodIzvodjenja
        {
            get { return godIzvodjenja; }

            set
            {
                if (godIzvodjenja != value)
                {
                    godIzvodjenja = value;
                    OnPropertyChanged("GodIzvodjenja");
                }
            }
        }

        private Profesor profesor;

        public Profesor Profesor
        {
            get { return profesor; }

            set
            {
                if (profesor != value)
                {
                    profesor = value;
                    OnPropertyChanged("Profesor");
                    OnPropertyChanged("ProfesorString");
                }
            }
        }

        private int espb;

        public int Espb
        {
            get { return espb; }

            set
            {
                if (espb != value)
                {
                    espb = value;
                    OnPropertyChanged("Espb");
                }
            }
        }
        public string Error => null;

        private Regex _NameRegex = new Regex("[A-Za-zČčĆćŠšĐđŽž0-9]+");
        private Regex _NameRegex2 = new Regex("[A-Za-zČčĆćŠšĐđŽž]+");
        private Regex _Sifra = new Regex("[E][0-9]{1,2}");
        

    

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Sifra")
                {
                    if (string.IsNullOrEmpty(Sifra))
                        return "Sifra predmeta je obavezna!";

                    Match match2 = _Sifra.Match(Sifra);
                    if (!match2.Success)
                        return "Sifra je formata npr E23 ili E2!";


                }
                else if (columnName == "Naziv")
                {
                    if (string.IsNullOrEmpty(Naziv))
                        return "Ime predmeta je obavezno!";

                    Match match2 = _NameRegex2.Match(Naziv);
                    if (!match2.Success)
                        return "Format nije ispravan. Pokusajte ponovo!";

                }
                else if (columnName == "Semestar")
                {
                    if (string.IsNullOrEmpty(Semestar.ToString()))
                        return "Semseter je obavezan!";
                    Match match2 = _NameRegex.Match(Semestar.ToString());

                    if (!match2.Success)
                        return "Format nije ispravan. Pokusajte ponovo!";


                }
                else if (columnName == "GodIzvodjenja")
                {
                    if (GodIzvodjenja < 0)

                        return "Godina izvodjenja predmeta mora biti pozitivna vrednost! ";


                }
                else if (columnName == "Espb")
                {
                    if (Espb < 0)
                        return "ESPB mora biti pozitivna vrednost";
                }

                return null;
            }

            
        }

               /* else if (columnName == "Predmetni profesor")
                {

                    if (string.IsNullOrEmpty(ProfesorString))
                        return "Profesor je obavezan!";

                    var parts = ProfesorString.Split(' ');
                    if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1]))
                        return "Ime i Prezime profesora su obavezni!";
                }*//*
                else if (columnName == "ESPB")
                {
                    if (Espb < 0)
                        return "ESPB mora biti pozitivna vrednost";
                }

                return null;
            }

        }*/


        private readonly string[] _validatedProperties = { "Sifra", "Naziv", "Semsetar", "GodIzvodjenja", "Espb" };
        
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

        public String prikaz;

        public String Prikaz
        {
            get
            {
                return sifra + " - " + naziv;
            }
            set
            {
                if (value != prikaz)
                {
                    prikaz = value;
                    OnPropertyChanged("Prikaz");
                }
            }
        }
        public Predmet ToPredmet()
        {
            
            return new Predmet(PredmetId, Sifra, Naziv, Semestar, GodIzvodjenja, Profesor, Espb);
        }


        public PredmetDTO() {
           Profesor = new Profesor();

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PredmetDTO(Predmet predmet)
        {
            PredmetId = predmet.PredmetId;
            Sifra = predmet.Sifra;
            Naziv = predmet.Naziv;
            Semestar = predmet.Semestar;
            GodIzvodjenja = predmet.GodinaIzvodjenjaPredmeta;
            Profesor = predmet.Profesor;
            Espb = predmet.Espb;
            Prikaz = sifra + " - " + naziv;
        }
        /*
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Inv(this, new PropertyChangedEventArgs(propertyName));
            }
        }*/

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}