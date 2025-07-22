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
            var sviPredmeti = new PredmetController()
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
            var dijalog = new DodavanjePredmetaProfesoru(Profesor)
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
            var lang = TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName;

            var selektovani = PredmetiProfesoraDataGrid.SelectedItems
                .Cast<PredmetDTO>()
                .ToList();

            if (selektovani.Count == 0)
            {
                string msg = (lang == "sr")
                    ? "Izaberite barem jedan predmet koji želite ukloniti."
                    : "Please select at least one subject to remove.";
                MessageBox.Show(msg);
                return;
            }

            string confirmMsg = (lang == "sr")
                ? "Da li ste sigurni da želite da uklonite profesora sa selektovanih predmeta?"
                : "Are you sure you want to remove the professor from the selected subjects?";

            string title = (lang == "sr") ? "Potvrda" : "Confirmation";

            var rezultat = MessageBox.Show(confirmMsg, title, MessageBoxButton.YesNo);

            if (rezultat == MessageBoxResult.Yes)
            {
                foreach (var predmet in selektovani)
                {
                    predmet.Profesor = new Profesor() { ProfId = -1 };
                    predmetController.Update(predmet.ToPredmet());
                    Profesor.PredmetiPredaje.Remove(predmet);
                }
                UcitajPredmete();
            }
        }




    }
}
