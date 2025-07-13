using CLI.Controller;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using GUI.Localization;

namespace GUI.View
{
    public partial class KatedraProzor : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        private KatedraController KatedraController { get; set; }
        private ProfesorController ProfesorController { get; set; }
        private PredmetController PredmetController { get; set; }  // Dodat PredmetController

        public ObservableCollection<KatedraDTO> Katedre { get; set; }
        public KatedraDTO? SelectedKatedra { get; set; }

        // Konstruktor sa PredmetController
        public KatedraProzor(KatedraController katedraController, ProfesorController profesorController, PredmetController predmetController)
        {
            InitializeComponent();
            app = (App)Application.Current;
            KatedraController = katedraController;
            ProfesorController = profesorController;
            PredmetController = predmetController;

            Katedre = new ObservableCollection<KatedraDTO>();
            DataContext = this;

            var sveKatedre = KatedraController.GetAllKatedra();

            foreach (var k in sveKatedre)
            {
                string imePrezime = "Nepostavljen";
                if (k.SefKatedre > 0)
                {
                    var profesor = ProfesorController.GetProfesorById(k.SefKatedre);
                    if (profesor != null)
                        imePrezime = profesor.Ime + " " + profesor.Prezime;
                }

                Katedre.Add(new KatedraDTO
                {
                    KatedraId = k.KatedraId,
                    NazivKatedre = k.NazivKatedre,
                    SefKatedre = k.SefKatedre,
                    ImePrezimeSefa = imePrezime
                });
            }
        }

        private void PrikaziProfesore_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedKatedra == null)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Molimo selektujte katedru.");
                }
                else
                {
                    MessageBox.Show("Please select a department.");
                }
                return;
            }

            var sviProfesori = ProfesorController.GetAllProfesori();
            var profesoriDTO = sviProfesori
                .Where(p => p.KatedraId == SelectedKatedra.KatedraId)
                .Select(p => new ProfesorDTO(p, p.Adresa))
                .ToList();

            var prozor = new ProfesoriZaKatedre(profesoriDTO, SelectedKatedra);
            prozor.ShowDialog();
        }

        private void PrikaziPredmete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedKatedra == null)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Molimo selektujte katedru.");
                }
                else
                {
                    MessageBox.Show("Please select a department.");
                }
                return;
            }

            var prozor = new KatedraPredmeti(SelectedKatedra, PredmetController, ProfesorController);
            prozor.ShowDialog();
        }
    }
}
