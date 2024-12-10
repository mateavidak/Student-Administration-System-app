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
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }




        public UpdatePredmet(PredmetDTO selectedPredmet,PredmetController predmetController)
        {
            InitializeComponent();
            DataContext = this;
            Predmet = selectedPredmet;
            predmetController = new PredmetController();
           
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
