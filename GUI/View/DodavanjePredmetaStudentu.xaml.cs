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
            /*  PredmetiZaDodavanje.Clear();

              foreach (var predmet in SviPredmeti)
              {/*
                  bool vecIma = Student.SpisakNepolozenihIspita.Any(p => p.PredmetId == predmet.PredmetId) ||
                                Student.SpisakPolozenihIspita.Any(p => p.PredmetId == predmet.PredmetId);

                  bool odgovarajucaGodina = Student.godinaUpisa >= predmet.GodIzvodjenja;

                  if (!vecIma && odgovarajucaGodina)
                  {*/
            //      PredmetiZaDodavanje.Add(predmet);
            //  }
            //  }*/

            var sviStudentPredmeti = studentpredemtController.DobaviSveStudentPredmete(); 

            // ID-jevi predmeta koje je student već upisao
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
            /*
            if (PredmetiListBox.SelectedItem is PredmetDTO selektovani)
            {
                Student.SpisakNepolozenihIspita.Add(selektovani);
                studentController.Update(Student.ToStudent());
                MessageBox.Show("Predmet uspjesno dodat.");
                Close();
            }
            else
            {
                MessageBox.Show("Morate izabrati predmet.");
            }*/
            if (PredmetiListBox.SelectedItem is PredmetDTO selektovani)
            {
                // Kreiraj novi zapis StudentPredmet i dodaj u fajl kroz DAO
                var noviStudentPredmet = new StudentPredmet
                {
                    IdStudenta = Student.Id,
                    IdPredmeta = selektovani.PredmetId
                };

                studentpredemtController.Add(noviStudentPredmet);
                PredmetiZaDodavanje.Remove(selektovani);

                MessageBox.Show("Predmet uspešno dodat.");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Morate izabrati predmet.");
            }

        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
