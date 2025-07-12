using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using System.ComponentModel;

using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using GUI.Localization;

namespace GUI.DTO
{
    public class KatedraDTO:INotifyPropertyChanged
    {

        private string GetValidationMessage(string keySr, string keyEn)
        {
            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                return keySr;
            else
                return keyEn;
        }

        public int KatedraId { get; set; }

        private string sifraKatedre;
        public string SifraKatedre
        {
            get { return sifraKatedre; }
            set
            {
                if (sifraKatedre != value)
                    sifraKatedre = value;
                OnPropertyChanged("SifraKatedre");
            }

        }


        private string nazivKatedre;
        public string NazivKatedre
        {
            get
            {
                return nazivKatedre;
            }
            set
            {
                if (nazivKatedre != value)
                    nazivKatedre = value;
                OnPropertyChanged("Naziv katedre");
            }

        }

        private int sefKatedre;
        public int SefKatedre
        {
            get { return sefKatedre; }
            set
            {
                if (sefKatedre != value)
                    sefKatedre = value;
                OnPropertyChanged("Sef katedre");
            }
        }


        private string imePrezimeSefa;
        public string ImePrezimeSefa
        {
            get { return imePrezimeSefa; }
            set
            {
                if (imePrezimeSefa != value)
                {
                    imePrezimeSefa = value;
                    OnPropertyChanged(nameof(ImePrezimeSefa));
                }
            }
        }




        public Katedra ToKatedra()
        {
            return new Katedra(KatedraId,sifraKatedre,nazivKatedre, sefKatedre);
        }

        public KatedraDTO() { }

        public KatedraDTO(Katedra katedra)
        {
            KatedraId = katedra.KatedraId;
            sifraKatedre = katedra.SifraKatedre;
            nazivKatedre = katedra.NazivKatedre;
            sefKatedre = katedra.SefKatedre;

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
