using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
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
using CLI.Observer;
using CLI.DAO;
using GUI.Localization;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for DodavanjePredmetaStudentu.xaml
    /// </summary>
    public partial class DodavanjePredmetaStudentu : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<PredmetDTO> PredmetiZaDodavanje { get; set; } = new();
        public ObservableCollection<PredmetDTO> SviPredmeti { get; set; }
        public StudentDTO Student { get; set; }

        private readonly StudentController studentController;
        private readonly PredmetController predmetController;
        private readonly StudentPredmetController studentpredemtController;

        public DodavanjePredmetaStudentu(StudentDTO student, StudentController studentController, PredmetController predmetController, StudentPredmetController studentPredmetController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;

            this.Student = student;
            this.studentController = studentController;
            this.predmetController = predmetController;
            this.studentpredemtController = studentPredmetController;

            SviPredmeti = new ObservableCollection<PredmetDTO>(
                predmetController.DobaviSvePredmete().Select(p => new PredmetDTO(p)));

            UcitajPredmete();

        }

        private void UcitajPredmete()
        {

            var sviStudentPredmeti = studentpredemtController.DobaviSveStudentPredmete(); 

            var predmetiVecDodata = sviStudentPredmeti
                .Where(sp => sp.IdStudenta == Student.Id)
                .Select(sp => sp.IdPredmeta)
                .ToHashSet();

            foreach (var predmet in SviPredmeti)
            {
                if (!predmetiVecDodata.Contains(predmet.PredmetId))
                {
                    bool vecIma = Student.SpisakPolozenihIspita.Any(p => p.PredmetId == predmet.PredmetId);

                    bool odgovarajucaGodina = Student.TrenutnaGodinaStudija >= predmet.GodIzvodjenja;

                    if (!vecIma && odgovarajucaGodina)
                    {

                        PredmetiZaDodavanje.Add(predmet);
                    }
                }
            }


        }


        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {

            if (PredmetiListBox.SelectedItem is PredmetDTO selektovani)
            {
                var noviStudentPredmet = new StudentPredmet
                {
                    IdStudenta = Student.Id,
                    IdPredmeta = selektovani.PredmetId
                };

                studentpredemtController.Add(noviStudentPredmet);
                PredmetiZaDodavanje.Remove(selektovani);

                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Predmet uspešno dodat.");
                }
                else
                {
                    MessageBox.Show("Subject successfully added.");
                }

                DialogResult = true;
                Close();

            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Morate izabrati predmet.");
                }
                else
                {
                    MessageBox.Show("You must select a subject.");
                }
            }

        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
