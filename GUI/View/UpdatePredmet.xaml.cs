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


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for UpdatePredmet.xaml
    /// </summary>
    public partial class UpdatePredmet : Window, INotifyPropertyChanged
    {

        public List<string> Semestri { get; set; } = new List<string> { "Letnji", "Zimski" };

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
            this.predmetController = predmetController;
            this.profesorController = profesorController;
            Predmet = selectedPredmet;
            predmetController = new PredmetController();
            ProfaString.Text = selectedPredmet.Profesor.Ime + " " + selectedPredmet.Profesor.Prezime; ;
            if (!string.IsNullOrWhiteSpace(ProfaString.Text))
            {
                DodajDugme.IsEnabled = false;
            }
            else
            {
                ObrisiDugme.IsEnabled = false;
            }

        }


        private void DodajProfu_Click(object sender, RoutedEventArgs e)
        {
            IzborProfesoraZaPredmet studentiUpdate = new IzborProfesoraZaPredmet(Predmet, profesorController, predmetController);
            studentiUpdate.Owner = this;  // Set the owner to MainWindow
            studentiUpdate.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            studentiUpdate.ShowDialog();
            if (Predmet.Profesor.Ime != string.Empty)
            {
                ProfaString.Text = Predmet.Profesor.Ime + " " + Predmet.Profesor.Prezime;
                DodajDugme.IsEnabled = false;
                ObrisiDugme.IsEnabled = true;
            }
        }

        private void ObrisiProfu_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Da li ste sigurni da zelite da uklonite profesora sa predmeta", "Brisanje profesora sa predmeta", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                Predmet.Profesor = new Profesor();
                predmetController.Update(Predmet.ToPredmet());
                ProfaString.Text = "";
                ObrisiDugme.IsEnabled = false;
                DodajDugme.IsEnabled = true;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

            predmetController.Add(Predmet.ToPredmet());
            Close();
            /* ZA VALIDACIJU
            if (Student.IsValid)
            {
                vehiclesController.Add(Vehicle.ToVehicle());
                Close();
            }
            else
            {
                MessageBox.Show("Vehicle can not be created. Not all fields are valid.");
            }*/
        }

        
        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                predmetController.Update(Predmet.ToPredmet());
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
    }
}
