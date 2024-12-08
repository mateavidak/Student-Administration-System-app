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
    public partial class UpdateProfesor : Window, INotifyPropertyChanged
    {
        //za combobox
        public List<string> Zvanja { get; set; } = new List<string> { "Redovan", "Vanredan" };



        public ProfesorDTO Profesor { get; set; }
        private ProfesorController profesorController;
        public event PropertyChangedEventHandler? PropertyChanged;

        public PredmetController predmetController1 { get; set; }

        public UpdateProfesor(ProfesorDTO selectedProfesor, PredmetController predmetController)
        {
            InitializeComponent();
            DataContext = this;
            Profesor = selectedProfesor; //selektovani profesor
            profesorController = new ProfesorController();
            this.predmetController1 = predmetController;

        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            profesorController.Update(Profesor.ToProfesor());

            Close();
        }

    }
}
