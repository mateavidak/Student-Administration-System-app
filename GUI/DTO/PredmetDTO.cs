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
using GUI.Localization;

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private string GetValidationMessage(string keySr, string keyEn)
        {
            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                return keySr;
            else
                return keyEn;
        }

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
        private Regex _godStudijaRegex = new Regex("^[1-4]$");


        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Sifra":
                        if (string.IsNullOrEmpty(Sifra))
                            return GetValidationMessage("Šifra predmeta je obavezna!", "Subject code is required!");

                        if (!_Sifra.IsMatch(Sifra))
                            return GetValidationMessage("Šifra je formata npr E23 ili E2!", "Code format example: E23 or E2!");
                        break;

                    case "Naziv":
                        if (string.IsNullOrEmpty(Naziv))
                            return GetValidationMessage("Ime predmeta je obavezno!", "Subject name is required!");

                        if (!_NameRegex2.IsMatch(Naziv))
                            return GetValidationMessage("Format nije ispravan. Pokušajte ponovo!", "Format not correct. Please try again!");
                        break;

                    case "Semestar":
                        if (string.IsNullOrEmpty(Semestar.ToString()))
                            return GetValidationMessage("Semestar ne sme biti prazan", "Semestar cannot be empty");

                        if (!_NameRegex2.IsMatch(Semestar.ToString()))
                            return "Format nije ispravan. Pokusajte ponovo!";
                        break;
                    case "GodIzvodjenja":
                        if (!_godStudijaRegex.IsMatch(GodIzvodjenja.ToString()))
                            return GetValidationMessage("Godina izvođenja predmeta mora biti između 1-4!", "Year of execution must be a between 1 and 4 value!");
                        break;

                    case "Espb":
                        if (Espb < 0)
                            return GetValidationMessage("ESPB mora biti pozitivna vrednost", "ESPB must be a positive value");
                        break;
                }

                return null;
            }
        }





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






        public String profesorString;

        public String ProfesorString
        {
            get
            {
                return Profesor.Ime + " " + Profesor.Prezime;
            }
            set
            {
                if (value != prikaz)
                {
                    profesorString = value;
                    OnPropertyChanged("ProfesorString");
                }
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
        public int? ProfesorId { get; set; }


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
            if (predmet.Profesor != null)
            {
                Profesor = predmet.Profesor;
                ProfesorId = predmet.Profesor.ProfId;
            }
            else
            {
                Profesor = new Profesor();
                ProfesorId = null;
            }
        }

        public PredmetDTO Clone()
        {
            return new PredmetDTO
            {
                PredmetId = this.PredmetId,
                Sifra = this.Sifra,
                Naziv = this.Naziv,
                Semestar = this.Semestar,
                GodIzvodjenja = this.GodIzvodjenja,
                Profesor = this.Profesor,
                Espb = this.Espb,
                Prikaz = this.Prikaz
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