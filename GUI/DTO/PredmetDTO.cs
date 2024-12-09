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
    public class PredmetDTO : INotifyPropertyChanged
    {

        public string ProfesorString
        {
            get
            {
                return $"{Profesor.Prezime}, {Profesor.Ime}";

            }
            set
            {
                var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    Profesor.Prezime = parts[0].Trim();
                    Profesor.Ime = parts[1].Trim();
                
                }
            }
        }
        public int PredmetId { get; set; }

        private int sifra;

        public int Sifra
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
                    OnPropertyChanged("Godina Izvodjenja Predmeta");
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

        private Regex _NameRegex = new Regex("[A - Za - z0-9]+");
        private Regex _NameRegex2 = new Regex("[A - Za - z]+");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Sifra predmeta")
                {
                    if (Sifra < 0)
                        return "Sifra predmeta mora biti pozitivna vrednost!";

                }
                else if (columnName == "Naziv predmeta")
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
                else if (columnName == "Godina izvodjenja")
                {
                    if (GodIzvodjenja < 0)

                        return "Godina izvodjenja predmeta mora biti pozitivna vrednost! ";


                }

                else if (columnName == "Predmetni profesor")
                {

                    if (string.IsNullOrEmpty(Profesor.ToString()))
                        return "Profesor je obavezan!";
                    Match match2 = _NameRegex.Match(Profesor.ToString());

                    if (!match2.Success)
                        return "Format nije ispravan. Pokusajte ponovo!";
                }

                else if (columnName == "ESPB")
                {
                    if (Espb < 0)
                        return "ESPB mora biti pozitivna vrednost";
                }

                return null;
            }

        }


        private readonly string[] _validatedProperties = { "Sifra predmeta", "Naziv predmeta", "Semsetar", "Godina izvodjenja", "Predmetni profesor", "ESPB" };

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

        public Predmet ToPredmet()
        {
            return new Predmet(PredmetId, Sifra, Naziv, Semestar, GodIzvodjenja, Profesor, Espb);
        }

        public PredmetDTO() { }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PredmetDTO(Predmet predmet)
        {
            PredmetId = predmet.PredmetId;
            sifra = predmet.Sifra;
            naziv = predmet.Naziv;
            semestar = predmet.Semestar;
            godIzvodjenja = predmet.GodinaIzvodjenjaPredmeta;
            profesor = predmet.Profesor;
            espb = predmet.Espb;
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