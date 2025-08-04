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
using CLI.Observer;
using GUI.DTO;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for StudentUslovPredmet.xaml
    /// </summary>
    public partial class StudentUslovPredmet : Window, IObserver
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }
        public ObservableCollection<StudentDTO> StudentiSlusaju { get; set; }
        public ObservableCollection<StudentDTO> PoloziliPrvi{ get; set; }
        public ObservableCollection<StudentDTO> PoloziliDrugi { get; set; }
        public StudentPredmetController studentPredmetController { get; set; }
        public OceneNaIspituController oceneNaIspituController { get; set; }
        public PredmetController predmetController { get; set; }
        public StudentController studentController { get; set; }
        public StudentDTO? SelectedStudent1 { get; set; }
        public PredmetDTO PrviPredmet;
        public Predmet DrugiPredmet;
        public StudentUslovPredmet(PredmetDTO prviPredmet)
        {

            InitializeComponent();
            app = (App)Application.Current;

            DataContext = this;

            PrviPredmet = prviPredmet;
            DrugiPredmet = new Predmet();
            Predmeti = new ObservableCollection<PredmetDTO>();
            StudentiSlusaju = new ObservableCollection<StudentDTO>();
            PoloziliPrvi = new ObservableCollection<StudentDTO>();
            PoloziliDrugi = new ObservableCollection<StudentDTO>();
            predmetController = new PredmetController();
            studentController = new StudentController();
            studentPredmetController = new StudentPredmetController();
            oceneNaIspituController = new OceneNaIspituController();



            PrviPredmetTextBox.Text = prviPredmet.Naziv;

            foreach (Predmet predmet in predmetController.DobaviSvePredmete())
            {
                bool isSelectedSubject = false;

                if (predmet.PredmetId == prviPredmet.PredmetId)
                {
                    isSelectedSubject = true;
                }

                if (!isSelectedSubject)
                {
                    Predmeti.Add(new PredmetDTO(predmet));
                }

            }
            DrugiPredmetComboBox.ItemsSource = Predmeti;
            DrugiPredmetComboBox.DisplayMemberPath = "Naziv";

        }

        private void CenterWindow(object sender, RoutedEventArgs e)
        {
            CenterWindowFunction();
        }

        private void CenterWindowFunction()
        {
            double SWidth = SystemParameters.PrimaryScreenWidth;
            double SHeight = SystemParameters.PrimaryScreenHeight;
            double WWidth = this.Width;
            double WHeight = this.Height;

            this.Left = (SWidth - WWidth) / 2;
            this.Top = (SHeight - WHeight) / 2;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(DrugiPredmetComboBox.Text))
            {
                MessageBox.Show("Make sure you select the second subject!", "Subject 2 required", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                string SecondSubjectName = DrugiPredmetComboBox.Text;
                foreach (Predmet predmet in predmetController.DobaviSvePredmete())
                {
                    if (predmet.Naziv == SecondSubjectName)
                    {
                        DrugiPredmet = predmet;
                    }
                }

                Update();

            }
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
        public void Update()
        {
            StudentiSlusaju.Clear();

            foreach (Student student in studentController.GetAllStudent())
            {
                bool isListeningtoFirst = false;
                bool isListeningtoSecond = false;

                foreach (StudentPredmet studentPredmet in studentPredmetController.DobaviSveStudentPredmete())
                {
                    if (studentPredmet.IdPredmeta == PrviPredmet.PredmetId && studentPredmet.IdStudenta == student.StudentId)
                    {
                        isListeningtoFirst = true;
                        break;
                    }
                }

                foreach (StudentPredmet studentPredmet in studentPredmetController.DobaviSveStudentPredmete())
                {
                    if (studentPredmet.IdPredmeta == DrugiPredmet.PredmetId && studentPredmet.IdStudenta == student.StudentId)
                    {
                        isListeningtoSecond = true;
                        break;
                    }
                }


                if (isListeningtoFirst && isListeningtoSecond)
                {
                    StudentiSlusaju.Add(new StudentDTO(student, student.Indeks,student.Adresa));
                }

            }
            
            PoloziliPrvi.Clear();
            PoloziliDrugi.Clear();

            foreach (Student student1 in studentController.GetAllStudent())
            {
                bool passedFirst = false;
                bool passedSecond = false;
                bool AttendingFirst = false;
                bool AttendingSecond = false;

                foreach (OcenaNaIspitu ocenaNaIspitu in oceneNaIspituController.GetAllOcjenaNaIspitu())
                {
                    if (ocenaNaIspitu.PredmetId == PrviPredmet.PredmetId && ocenaNaIspitu.StudentKojiJePolozioIspit == student1.StudentId)
                    {
                        passedFirst = true;
                        break;
                    }
                }
                foreach (OcenaNaIspitu ocenaNaIspitu in oceneNaIspituController.GetAllOcjenaNaIspitu())
                {
                    if (ocenaNaIspitu.PredmetId == DrugiPredmet.PredmetId && ocenaNaIspitu.StudentKojiJePolozioIspit == student1.StudentId)
                    {
                        passedSecond = true;
                        break;
                    }
                }
                foreach (StudentPredmet studentPredmet in studentPredmetController.DobaviSveStudentPredmete())
                {
                    if (studentPredmet.IdPredmeta == PrviPredmet.PredmetId && studentPredmet.IdStudenta == student1.StudentId)
                    {
                        AttendingFirst = true;
                        break;
                    }
                }
                foreach (StudentPredmet studentPredmet in studentPredmetController.DobaviSveStudentPredmete())
                {
                    if (studentPredmet.IdPredmeta == DrugiPredmet.PredmetId && studentPredmet.IdStudenta == student1.StudentId)
                    {
                        AttendingSecond = true;
                        break;
                    }
                }


                if (passedFirst && !passedSecond && AttendingSecond)
                {
                    PoloziliPrvi.Add(new StudentDTO(student1,student1.Indeks,student1.Adresa));
                }
                else if (!passedFirst && passedSecond && AttendingFirst)
                {
                    PoloziliDrugi.Add(new StudentDTO(student1, student1.Indeks, student1.Adresa));
                }
            }

        }
    }
}
