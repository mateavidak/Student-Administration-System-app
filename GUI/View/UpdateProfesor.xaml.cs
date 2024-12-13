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
    public partial class UpdateProfesor : Window//, INotifyPropertyChanged
    {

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
       // public DateTime dateTime { get; set; }

        public string Email;

        public int ProfId;


        public string ZvanjeProf;
        public int GodineStazaProf;
       // public ProfesorDTO Professor { get; set; }
       // public SubjectDTO subject { get; set; }

        private ProfesorController ProfesorController;
        private AdresaController AdresaController;
        public ProfesorDTO Profesor { get; set; }
        private ProfesorController profesorController;
        private AdresaController adresaController;

        public List<string> Zvanje { get; set; } = new List<string> { "Redovan", "Vanredan", "Docent", "Asistent" };


        // public ObservableCollection<SubjectDTO> Subjects { get; set; }
        public UpdateProfesor(ProfesorController profesorcontroller, ProfesorDTO selectedProfesor, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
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
    

        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                // Profesor.DatumRodjenja = new DateOnly(DatumRodjenja.Year, DatumRodjenja.Month, DatumRodjenja.Day);
                AdresaController.Update(Profesor.ToAdresa());
                ProfesorController.Update(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Professor can not be updated. Not all fields are valid.");

            }
        }

       

        
  
       // public event PropertyChangedEventHandler? PropertyChanged;
        //public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        /*
        public UpdateProfesor(ProfesorDTO selectedProfesor, ProfesorController profesorController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            Profesor = selectedProfesor; //selektovani profesor
            profesorController = new ProfesorController();
            this.profesorController = profesorController;
            this.adresaController = adresaController;
        }
        */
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

        //  private void Delete_Click(object sender, RoutedEventArgs e)
        // {
        //   profesorController.Delete(Profesor.ProfId);
        //  Close();
        //}

      

            private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}
