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
using GUI.Localization;

namespace GUI.View
{
    public partial class AddProfesor : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ProfesorDTO Profesor { get; set; }

        private ProfesorController profesorController;

        private AdresaController adresaController;

        public AddProfesor(ProfesorController profesorController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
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
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Profesor ne može biti kreiran. Nisu sva polja validna.");
                }
                else
                {
                    MessageBox.Show("Professor can not be created. Not all fields are valid.");
                }
            }
        }
      
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
