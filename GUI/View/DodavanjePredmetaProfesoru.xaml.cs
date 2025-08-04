using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for DodavanjePredmetaProfesoru.xaml
    /// </summary>
    public partial class DodavanjePredmetaProfesoru : Window
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<PredmetDTO> DostupniPredmeti { get; set; }
        public ObservableCollection<PredmetDTO> SelektovaniPredmeti { get; set; } = new();
        private readonly ProfesorDTO profesor;
        private readonly PredmetController predmetController;

        public DodavanjePredmetaProfesoru(ProfesorDTO profesorDTO, PredmetController predmetController)
        {
            InitializeComponent();

            app = (App)Application.Current;
            this.profesor = profesorDTO;
            this.predmetController = predmetController;

            // Učitaj sve predmete koje niko ne predaje
            var sviPredmeti = predmetController.DobaviSvePredmete()
                .Where(p => p.Profesor == null || p.Profesor.ProfId==-1)
                .Select(p => new PredmetDTO(p))
                .ToList();

            DostupniPredmeti = new ObservableCollection<PredmetDTO>(sviPredmeti);
            PredmetiListBox.ItemsSource = DostupniPredmeti;

            DataContext = this;


        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            var selektovani = PredmetiListBox.SelectedItems.Cast<PredmetDTO>().ToList();
            if (selektovani.Count == 0)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Morate izabrati barem jedan predmet.");
                }
                else
                {
                    MessageBox.Show("You must select at least one subject.");
                }
                return;
            }

            foreach (var predmet in selektovani)
            {
                predmet.Profesor = profesor.ToProfesor(); // dodaje profesora
                predmetController.Update(predmet.ToPredmet());
                profesor.PredmetiPredaje.Add(predmet);
            }

            this.DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            Close();
        }


    }
}

