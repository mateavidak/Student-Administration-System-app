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
using CLI.Controller;
using CLI.Model;
using GUI.DTO;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesoriZaKatedre.xaml
    /// </summary>
    public partial class ProfesoriZaKatedre : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";

        private List<ProfesorDTO> profesori;
        private KatedraDTO katedra;

        private ProfesorController profesorController = new ProfesorController();
        private KatedraController katedraController = new KatedraController();

        public ProfesorDTO SelectedProfesor { get; set; }
        public ProfesoriZaKatedre(List<ProfesorDTO> profesori, KatedraDTO katedra)
        {
            InitializeComponent();
            app = (App)Application.Current;
            this.profesori = profesori;
            this.katedra = katedra;
            ProfesoriDataGrid.ItemsSource = profesori;
        }


        private void PostaviSefa_Click(object sender, RoutedEventArgs e)
        {
            if (ProfesoriDataGrid.SelectedItem is not ProfesorDTO selektovan)
            {
                MessageBox.Show("Molimo selektujte profesora.");
                return;
            }

            if (katedra.SefKatedre == selektovan.ProfId)
            {
                MessageBox.Show($"Profesor {selektovan.Ime} {selektovan.Prezime} je već šef katedre.");
                return;
            }


            if (selektovan.Zvanje != "Redovan" && selektovan.Zvanje != "Vanredan")
            {
                MessageBox.Show("Profesor mora imati zvanje redovnog ili vanrednog profesora.");
                return;
            }

            if (selektovan.GodineStaza < 5)

            {
                MessageBox.Show("Profesor mora imati najmanje 5 godina radnog staža.");
                return;
            }

            // Ažuriranje katedre
            katedra.SefKatedre = selektovan.ProfId;
            katedraController.Update(katedra.ToKatedra());
            katedra.ImePrezimeSefa = selektovan.Ime + " " + selektovan.Prezime;
            MessageBox.Show($"Profesor {selektovan.Ime} {selektovan.Prezime} postavljen za šefa katedre.");
            Close();

        }
    }
}
