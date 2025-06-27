using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace GUI.DTO
{
    public class OceneNaIspituDTO:INotifyPropertyChanged
    {
        public int OcjenaId { get; set; }
        private string studentKojiJePolozioIspit;
        public string StudentKojiJePolozioIspit
        {
            get { return studentKojiJePolozioIspit; }
            set
            {
                if (studentKojiJePolozioIspit != value)
                {
                    studentKojiJePolozioIspit = value;
                    OnPropertyChanged("StudentKojiJePolozioIpsit");

                }
            }
        }

        private int predmetId;
        public int PredmetId
        {
            get
            {
                return predmetId;
            }
            set
            {
                if (predmetId != value)
                {
                    predmetId = value;
                    OnPropertyChanged("Predmet");
                }
            }
        }

        private Ocjene ocjene;
        public Ocjene Ocjene
        {
            get
            {
                return ocjene;
            }
            set
            {
                if (ocjene != value)
                {
                    ocjene = value;
                    OnPropertyChanged("Ocjena");
                }
            }
        }

        private DateOnly datumPolaganjaIspita;
        public DateOnly DatumPolaganjaIspita
        {
            get
            {
                return datumPolaganjaIspita;
            }
            set
            {
                if (datumPolaganjaIspita != value)
                {
                    datumPolaganjaIspita = value;
                    OnPropertyChanged("DatumPolaganjaIspita");
                }
            }
        }

        



      

        public OceneNaIspituDTO() {
            Ocjene = new Ocjene();
        }

        public OceneNaIspituDTO(OcenaNaIspitu ocena)
        {
            studentKojiJePolozioIspit = ocena.StudentKojiJePolozioIspit;
            predmetId = ocena.PredmetId;
            ocjene = ocena.Ocjene;
            datumPolaganjaIspita = ocena.DatumPolaganjaIspita;


        }


        public OcenaNaIspitu ToOcenaNaIspitu()
        {
            return new OcenaNaIspitu(studentKojiJePolozioIspit,predmetId,ocjene,datumPolaganjaIspita);

        }
        public event PropertyChangedEventHandler? PropertyChanged;

       

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


}
