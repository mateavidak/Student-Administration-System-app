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



namespace GUI.View
{
    public partial class UpdateProfesor : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";


        public string Prezime;

        public string Ime;

        public DateTime DatumRodjenja;
        public int AdresaId;
        public string Ulica;
        public string Broj;
        public string Grad;
        public string Drzava;
        public Adresa Adresa;
        public string Telefon;
       

        public string Email;

        public int ProfId;


        public string ZvanjeProf;
        public int GodineStazaProf;
       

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
            DataContext = this;
            app = (App)Application.Current;
            this.Profesor = selectedProfesor;
            Prezime = this.Profesor.Prezime;
            Ime = this.Profesor.Ime;
            DatumRodjenja = this.Profesor.DatumRodjenja;

            AdresaId = this.Profesor.AdresaId;
            Ulica = this.Profesor.Ulica;
            Broj = this.Profesor.Broj;
            Grad = this.Profesor.Grad;
            Drzava = this.Profesor.Drzava;
            Adresa Adresa = new Adresa(AdresaId, Ulica, Broj, Grad, Drzava);
            this.DatumRodjenja = new DateTime(DatumRodjenja.Year, DatumRodjenja.Month, DatumRodjenja.Day);

            Telefon = this.Profesor.Telefon;
            Email = this.Profesor.Email;
            ProfId = this.Profesor.ProfId;

            Zvanje = new List<string> { "Redovan", "Vanredan", "Docent", "Asistent" };

            ZvanjeProf = this.Profesor.Zvanje;
            GodineStazaProf = this.Profesor.GodineStaza;
            DataContext = this;
            this.ProfesorController = profesorcontroller;
            this.AdresaController = adresaController;
            this.predmetController = predmetController;
            UcitajPredmete();
    

        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                
                AdresaController.Update(Profesor.ToAdresa());
                ProfesorController.Update(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Professor can not be updated. Not all fields are valid.");

            }
        }

      
        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AdresaController.Update(Profesor.ToAdresa());
                ProfesorController.Update(Profesor.ToProfesor());
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške: " + ex.Message);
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
            var selektovani = PredmetiProfesoraDataGrid.SelectedItems
                .Cast<PredmetDTO>()
                .ToList();

            if (selektovani.Count == 0)
            {
                MessageBox.Show("Izaberite barem jedan predmet koji želite ukloniti.");
                return;
            }

            var rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da uklonite profesora sa selektovanih predmeta?",
                "Potvrda",
                MessageBoxButton.YesNo);

            if (rezultat == MessageBoxResult.Yes)
            {
                foreach (var predmet in selektovani)
                {
                    predmet.Profesor = null;
                    predmetController.Update(predmet.ToPredmet());
                }
                UcitajPredmete();
            }
        }




    }
}
