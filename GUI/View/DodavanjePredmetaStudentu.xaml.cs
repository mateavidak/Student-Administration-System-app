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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for DodavanjePredmetaStudentu.xaml
    /// </summary>
    public partial class DodavanjePredmetaStudentu : Window
    {
        private readonly Student student;
        private readonly List<Predmet> dostupniPredmeti;

        public DodavanjePredmetaStudentu(Student student)
        {
            InitializeComponent();
            this.student = student;

            var sviPredmeti = new PredmetController().DobaviSvePredmete();

            dostupniPredmeti = sviPredmeti
                .Where(p =>
                    !student.SpisakPolozenihIspita.Any(po => po.Sifra == p.Sifra) &&
                    !student.SpisakNepolozenihIspita.Any(ne => ne.Sifra == p.Sifra) &&
                    student.TrenutnaGodinaStudija >= p.GodinaIzvodjenjaPredmeta
                ).ToList();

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

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            var izabrani = PredmetiListBox.SelectedItem;
            if (izabrani == null)
            {
                MessageBox.Show("MIzaberite predmet.");
                return;
            }

            var originalPredmet = (Predmet)izabrani.GetType().GetProperty("Original").GetValue(izabrani);
            student.SpisakNepolozenihIspita.Add(originalPredmet);

        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            Close();
        }
    }
}
