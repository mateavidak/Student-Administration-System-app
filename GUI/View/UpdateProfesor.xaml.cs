using CLI.Controller;
using CLI.Model;
using CLI.DAO;
using GUI.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Net;
using GUI.Localization;



namespace GUI.View
{
    public partial class UpdateProfesor : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";


       

        private ProfesorController ProfesorController;
        private AdresaController AdresaController;
        public ProfesorDTO Profesor { get; set; }
        private ProfesorController profesorController;
        private AdresaController adresaController;
        private PredmetController predmetController;
        public List<string> Zvanje { get; set; } = new List<string> { "Redovan", "Vanredan", "Docent", "Asistent" };
        private List<PredmetDTO> predmetiProfesora;




        public UpdateProfesor(ProfesorController profesorcontroller, ProfesorDTO selectedProfesor, AdresaController adresaController, PredmetController predmetController)
        {
            InitializeComponent();
            this.Profesor = selectedProfesor.Clone();
            DataContext = this;
            app = (App)Application.Current;

            this.ProfesorController = profesorcontroller;
            this.AdresaController = adresaController;
            this.predmetController = predmetController;
            UcitajPredmete();
    

        }


        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                AdresaController.Update(Profesor.ToAdresa());
                ProfesorController.Update(Profesor.ToProfesor());
                Close();
            }
            else
            {
                var lang = TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName;
                string msg = (lang == "sr")
                    ? "Profesor ne može biti ažuriran. Nisu sva polja ispravna."
                    : "Professor cannot be updated. Not all fields are valid.";

                MessageBox.Show(msg);
            }

        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UcitajPredmete()
        {
            var sviPredmeti = predmetController
                .DobaviSvePredmete()
                .Select(p => new PredmetDTO(p)) // DTO konverzija
                .ToList();

            predmetiProfesora = sviPredmeti
                .Where(p => p.Profesor != null && p.Profesor.ProfId == Profesor.ProfId)
                .ToList();

            PredmetiProfesoraDataGrid.ItemsSource = null;
            PredmetiProfesoraDataGrid.ItemsSource = predmetiProfesora;
        }

        private void DodajPredmet_Click(object sender, RoutedEventArgs e)
        {
            var dijalog = new DodavanjePredmetaProfesoru(Profesor,predmetController)
            {
                Owner = this
            };

            if (dijalog.ShowDialog() == true)
            {
                UcitajPredmete();
            }
        }
        private void UkloniPredmet_Click(object sender, RoutedEventArgs e)
        {
            if (PredmetiProfesoraDataGrid.SelectedItem is PredmetDTO selected)
            {
                string pitanje, naslov;

                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    pitanje = "Da li ste sigurni da želite da uklonite profesora sa predmeta?";
                    naslov = "Uklanjanje profesora sa predmeta";
                }
                else
                {
                    pitanje = "Are you sure you want to remove the professor from the subject?";
                    naslov = "Remove Professor from Subject";
                }

                var rezultat = MessageBox.Show(pitanje, naslov, MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (rezultat == MessageBoxResult.Yes)
                {
                    selected.Profesor = new Profesor() { ProfId = -1 };
                    predmetController.Update(selected.ToPredmet());

                    predmetiProfesora.Remove(selected);

                    PredmetiProfesoraDataGrid.ItemsSource = null;
                    PredmetiProfesoraDataGrid.ItemsSource = predmetiProfesora;
                }
            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Izaberite predmet koji želite ukloniti.");
                }
                else
                {
                    MessageBox.Show("Please select a subject to remove.");
                }
            }
        }






    }
}
