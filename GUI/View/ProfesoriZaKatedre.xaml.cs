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
using GUI.Localization;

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
            var lang = TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName;

            if (ProfesoriDataGrid.SelectedItem is not ProfesorDTO selektovan)
            {
                if (lang == "sr")
                    MessageBox.Show("Molimo selektujte profesora.");
                else
                    MessageBox.Show("Please select a professor.");
                return;
            }

            if (katedra.SefKatedre == selektovan.ProfId)
            {
                if (lang == "sr")
                    MessageBox.Show($"Profesor {selektovan.Ime} {selektovan.Prezime} je već šef katedre.");
                else
                    MessageBox.Show($"Professor {selektovan.Ime} {selektovan.Prezime} is already the head of the department.");
                return;
            }

            if (selektovan.Zvanje != "Redovan" && selektovan.Zvanje != "Vanredan")
            {
                if (lang == "sr")
                    MessageBox.Show("Profesor mora imati zvanje redovnog ili vanrednog profesora.");
                else
                    MessageBox.Show("The professor must hold the title of full or associate professor.");
                return;
            }

            if (selektovan.GodineStaza < 5)
            {
                if (lang == "sr")
                    MessageBox.Show("Profesor mora imati najmanje 5 godina radnog staža.");
                else
                    MessageBox.Show("The professor must have at least 5 years of work experience.");
                return;
            }

            // Ažuriranje katedre
            katedra.SefKatedre = selektovan.ProfId;
            katedraController.Update(katedra.ToKatedra());
            katedra.ImePrezimeSefa = selektovan.Ime + " " + selektovan.Prezime;

            if (lang == "sr")
                MessageBox.Show($"Profesor {selektovan.Ime} {selektovan.Prezime} postavljen za šefa katedre.");
            else
                MessageBox.Show($"Professor {selektovan.Ime} {selektovan.Prezime} has been assigned as the head of the department.");

            Close();
        }

    }
}
