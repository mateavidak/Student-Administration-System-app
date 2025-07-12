using CLI.Model;
using GUI.DTO;
using GUI.Localization;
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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for UpisOcene.xaml
    /// </summary>
    public partial class UpisOcene : Window
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public OceneNaIspituDTO NovaOcena { get; private set; }

        private readonly PredmetDTO predmet;
        private readonly int studentId;
        public UpisOcene(PredmetDTO predmet, int studentId)
        {
            InitializeComponent();
            app = (App)Application.Current;
            this.predmet = predmet;
            this.studentId = studentId;

            SifraTextBox.Text = predmet.Sifra.ToString();
            NazivTextBox.Text = predmet.Naziv;

        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(OcenaTextBox.Text, out int ocena) || ocena < 6 || ocena > 10)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Ocena mora biti broj između 6 i 10.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Grade must be a number between 6 and 10.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                return;
            }

            if (DatumDatePicker.SelectedDate == null)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Morate izabrati datum.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("You must select a date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                return;
            }

            DateOnly datumPolaganja = DateOnly.FromDateTime(DatumDatePicker.SelectedDate.Value);

            NovaOcena = new OceneNaIspituDTO
            {
                PredmetId = predmet.PredmetId,
                StudentKojiJePolozioIspit = studentId,
                Ocjene = (Ocjene)ocena,
                DatumPolaganjaIspita = datumPolaganja
            };

            DialogResult = true;
            Close();

        }

        private void Otkazi_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
