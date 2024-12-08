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
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddProfesor.xaml
    /// </summary>
    public partial class AddProfesor : Window
    {
        public ProfesorDTO Profesor { get; set; }

        private ProfesorController profesorController;

        public AddProfesor(ProfesorController profesorController)
        {
            InitializeComponent();
            DataContext = this;
            Profesor = new ProfesorDTO();
            this.profesorController = profesorController;

        }

        public List<string> Zvanja { get; set; } = new List<string> { "Redovan", "Vanredan" }; //za realizaciju comboboxa

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Profesor.IsValid)
            {
                profesorController.Add(Profesor.ToProfesor());
                Close();
            }
            else
            {
                MessageBox.Show("Profesor ne moze biti kreiran -> nisu sva polja validna.");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            profesorController.Delete(Profesor.ProfId);
            Close();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            profesorController.Update(Profesor.ToProfesor());
            Close();
        }

        public void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
