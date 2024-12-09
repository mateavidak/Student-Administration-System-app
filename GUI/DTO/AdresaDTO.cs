using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Runtime.CompilerServices;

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

        public Adresa ToAdresa()
        {
            return new Adresa(AdresaId, Ulica, Broj, Grad, Drzava);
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
