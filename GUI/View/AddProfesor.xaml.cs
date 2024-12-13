using System;
using System.Collections.Generic;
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

using GUI.DTO;
using CLI.Controller;
using CLI.Model;
using System.Net;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddProfesor.xaml
    /// </summary>
    public partial class AddProfesor : Window
    {
        public ProfesorDTO Profesor { get; set; }

        private ProfesorController profesorController;

        private AdresaController adresaController;

        public AddProfesor(ProfesorController profesorController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            Profesor = new ProfesorDTO();
            this.adresaController = adresaController;
            this.profesorController = profesorController;

        }

        public List<string> Zvanja { get; set; } = new List<string> { "Redovan", "Vanredan", "Docent", "Asistent" }; //za realizaciju comboboxa


        private void Add_Click(object sender, RoutedEventArgs e)
        {

            if (Profesor.IsValid)
            { 
            adresaController.Add(Profesor.ToAdresa());
            profesorController.Add(Profesor.ToProfesor());
                Close();
            }
            else
          {
                  MessageBox.Show("Profesor can not be created. Not all fields are valid.");
          }

}

    
                
               
                //if (Profesor.IsValid)
                //{
                //    profesorController.Add(Profesor.ToProfesor());
                //    Close();
                ////}
                //else 
                //{
                //  MessageBox.Show("Profesor can not be created. Not all fields are valid.");
                //}

      
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
