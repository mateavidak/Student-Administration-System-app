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



namespace GUI.View
{
    public partial class UpdateProfesor : Window//, INotifyPropertyChanged
    {

        public List<string> Zvanje { get; set; } = new List<string> { "Redovan", "Vanredan" };



        public ProfesorDTO Profesor { get; set; }
        private ProfesorController profesorController;
        private AdresaController adresaController;
       // public event PropertyChangedEventHandler? PropertyChanged;
        //public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public UpdateProfesor(ProfesorDTO selectedProfesor, ProfesorController profesorController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            Profesor = selectedProfesor; //selektovani profesor
            profesorController = new ProfesorController();
            this.profesorController = profesorController;
            this.adresaController = adresaController;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                adresaController.Update(Profesor.ToAdresa());
                profesorController.Update(Profesor.ToProfesor());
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
