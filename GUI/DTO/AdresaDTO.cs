using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace GUI.DTO
{
    public class AdresaDTO : INotifyPropertyChanged
    {
        public int AdresaId { get; set; }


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

        public string Error => null;

        private Regex _NameRegex = new Regex("[A-Za-z0-9-]+");
        private Regex _NumberRegex = new Regex("[0-9]+");
        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ulica")
                {
                    if (string.IsNullOrEmpty(Ulica))
                        return "Ulica is required";

                    Match match = _NameRegex.Match(Ulica);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Broj")
                {
                    if (string.IsNullOrEmpty(Broj))
                        return "Broj is required";

                    Match match = _NumberRegex.Match(Broj);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Grad")
                {
                    if (string.IsNullOrEmpty(Grad))
                        return "Grad is required";

                    Match match = _NameRegex.Match(Grad);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Drzava")
                {
                    if (string.IsNullOrEmpty(Drzava))
                        return "Drzava is required";

                    Match match = _NameRegex.Match(Drzava);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }


                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Ulica", "Broj", "Grad", "Drzava" };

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


        public Adresa ToAdresa()
        {
            return new Adresa(Ulica, Broj, Grad, Drzava); //adresaId
        }

        public AdresaDTO() { }

        public event PropertyChangedEventHandler? PropertyChanged;

        public AdresaDTO(Adresa adresa)
        {
            AdresaId = adresa.AdresaId;
            ulica = adresa.Ulica;
            broj = adresa.Broj;
            grad = adresa.Grad;
            drzava = adresa.Drzava;
        }
          

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }





    }
}
