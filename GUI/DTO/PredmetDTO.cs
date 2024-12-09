using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using CLI.Model;
using System.Runtime.CompilerServices;
using System.Reflection;

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged
    {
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