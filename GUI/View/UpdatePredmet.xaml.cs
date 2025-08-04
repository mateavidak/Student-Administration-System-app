using CLI.Controller;
using GUI.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using CLI.Observer;

using CLI.Model;
using CLI.DAO;
using GUI.View;
using System.Diagnostics;
using System.Collections.ObjectModel;
using GUI.Localization;


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for UpdatePredmet.xaml
    /// </summary>
    public partial class UpdatePredmet : Window, INotifyPropertyChanged
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";


        public List<Semestar> Semestri { get; set; } = Enum.GetValues(typeof(Semestar)).Cast<Semestar>().ToList();


        public PredmetDTO Predmet { get; set; }

        private PredmetController predmetController;
        private ProfesorController profesorController;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }




        public UpdatePredmet(PredmetDTO selectedPredmet,PredmetController predmetController,ProfesorController profesorController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;

            // this.Predmet = selectedPredmet;
            this.Predmet = selectedPredmet.Clone();

            this.predmetController = predmetController;
            this.profesorController = profesorController;
            if (Predmet.Profesor != null)
            {
                if (string.IsNullOrEmpty(Predmet.Profesor.Ime) && Predmet.Profesor.ProfId >= 0)
                {
                    Predmet.Profesor = profesorController.GetProfesorById(Predmet.Profesor.ProfId);
                }

                if (Predmet.Profesor != null && !string.IsNullOrEmpty(Predmet.Profesor.Ime) && !string.IsNullOrEmpty(Predmet.Profesor.Prezime))
                {
                    ProfaString.Text = Predmet.Profesor.Ime + " " + Predmet.Profesor.Prezime;
                    DodajDugme.IsEnabled = false;
                    ObrisiDugme.IsEnabled = true;
                }
                else
                {
                    ProfaString.Text = "";
                    DodajDugme.IsEnabled = true;
                    ObrisiDugme.IsEnabled = false;
                }
            }
            else
            {
                ProfaString.Text = "";
                DodajDugme.IsEnabled = true;
                ObrisiDugme.IsEnabled = false;
            }

        }


        private void DodajProfu_Click(object sender, RoutedEventArgs e)
        {
            IzborProfesoraZaPredmet studentiUpdate = new IzborProfesoraZaPredmet(Predmet, profesorController, predmetController);
            studentiUpdate.Owner = this;  
            studentiUpdate.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            studentiUpdate.ShowDialog();
            if (Predmet.Profesor!=null)
            {
                
                ProfaString.Text = Predmet.Profesor.Ime + " " + Predmet.Profesor.Prezime;
                DodajDugme.IsEnabled = false;
                ObrisiDugme.IsEnabled = true;
            }
        }

        private void ObrisiProfu_Click(object sender, RoutedEventArgs e)
        {
            var lang = TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName;

            string msg = (lang == "sr")
                ? "Da li ste sigurni da želite da uklonite profesora sa predmeta?"
                : "Are you sure you want to remove the professor from the subject?";

            string title = (lang == "sr")
                ? "Brisanje profesora sa predmeta"
                : "Removing professor from subject";

            MessageBoxResult result = MessageBox.Show(msg, title, MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                Predmet.Profesor.PredmetiPredaje.RemoveAll(p => p.PredmetId == Predmet.PredmetId);
                Predmet.Profesor = new Profesor() { ProfId = -1 };
                predmetController.Update(Predmet.ToPredmet());
                ProfaString.Text = "";
                ObrisiDugme.IsEnabled = false;
                DodajDugme.IsEnabled = true;
            }
        }
        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            var lang = TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName;

            if (Predmet.IsValid)
            {

                profesorController.Save();
                predmetController.Update(Predmet.ToPredmet());
                Close();
            }
            else
            {
                string msg = (lang == "sr")
                    ? "Došlo je do greške"
                    : "An error has occurred";

                MessageBox.Show(msg);
            }
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
