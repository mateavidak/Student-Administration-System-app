using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CLI.Controller;
using CLI.Model;
using GUI.DTO;

namespace GUI.View
{
    public partial class KatedraPredmeti : Window
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<KatedraPredmetDTO> Predmeti { get; set; }
        private ICollectionView predmetiView;

        private KatedraDTO selectedKatedra;
        private PredmetController predmetController;
        private ProfesorController profesorController;

        public KatedraPredmeti(KatedraDTO katedra,
                               PredmetController predmetController,
                               ProfesorController profesorController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;

            this.selectedKatedra = katedra;
            this.predmetController = predmetController;
            this.profesorController = profesorController;

            Predmeti = new ObservableCollection<KatedraPredmetDTO>();
            UcitajPredmeteSaKatedre();
        }

        private void UcitajPredmeteSaKatedre()
        {
            Predmeti.Clear();

            var sviPredmeti = predmetController.DobaviSvePredmete();
            var sviProfesori = profesorController.GetAllProfesori();

            foreach (var predmet in sviPredmeti)
            {
                if (predmet.Profesor != null)
                {
                    var profesor = sviProfesori.FirstOrDefault(p => p.ProfId == predmet.Profesor.ProfId);
                    if (profesor != null && profesor.KatedraId == selectedKatedra.KatedraId)
                    {
                        Predmeti.Add(new KatedraPredmetDTO
                        {
                            NazivPredmeta = predmet.Naziv,
                            ProfesorIme = profesor.Ime,
                            ProfesorPrezime = profesor.Prezime,
                            KatedraNaziv = selectedKatedra.NazivKatedre 
                        });
                    }
                }
            }

            predmetiView = CollectionViewSource.GetDefaultView(Predmeti);
            PredmetiDataGrid.ItemsSource = predmetiView;
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            string filter = txtPretraga.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(filter))
            {
                predmetiView.Filter = null;
            }
            else
            {
                var parts = filter.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

                predmetiView.Filter = obj =>
                {
                    if (obj is KatedraPredmetDTO dto)
                    {
                        var ime = dto.ProfesorIme.ToLower();
                        var prezime = dto.ProfesorPrezime.ToLower();
                        var predmet = dto.NazivPredmeta.ToLower();

                        if (parts.Length == 1)
                        {
                            return prezime.Contains(parts[0]) || predmet.Contains(parts[0]);
                        }
                        else if (parts.Length >= 2)
                        {
                            return prezime.Contains(parts[0]) && ime.Contains(parts[1]);
                        }
                    }
                    return false;
                };
            }

            predmetiView.Refresh();
        }
    }
}
