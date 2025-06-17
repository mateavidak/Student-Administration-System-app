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
    /// Interaction logic for DodavanjePredmetaProfesoru.xaml
    /// </summary>
    public partial class DodavanjePredmetaProfesoru : Window
    {
        private readonly ProfesorDTO profesor;
        private readonly List<PredmetDTO> dostupniPredmeti;

        public DodavanjePredmetaProfesoru(ProfesorDTO profesor)
        {
            InitializeComponent();
            this.profesor = profesor;

            // Dohvatanje svih predmeta preko DTO
            var sviPredmeti = new PredmetController()
                .DobaviSvePredmete()
                .Select(p => new PredmetDTO(p))
                .ToList();

            // Filtriraj predmete koje niko ne predaje
            dostupniPredmeti = sviPredmeti
                .Where(p => p.Profesor == null || p.Profesor.ProfId == 0)
                .ToList();

            var prikazPredmeti = dostupniPredmeti
                .Select(p => new
                {
                    Tekst = $"{p.Sifra} - {p.Naziv}",
                    Original = p
                })
                .ToList();

            PredmetiListBox.ItemsSource = prikazPredmeti;
            PredmetiListBox.DisplayMemberPath = "Tekst";
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            var selektovani = PredmetiListBox.SelectedItems.Cast<dynamic>().ToList();

            if (selektovani.Count == 0)
            {
                MessageBox.Show("Morate izabrati barem jedan predmet.");
                return;
            }

            foreach (var item in selektovani)
            {
                PredmetDTO predmet = item.Original;

                predmet.Profesor = profesor.ToProfesor();

                new PredmetController().Update(predmet.ToPredmet());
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

