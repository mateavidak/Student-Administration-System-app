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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesorStudenti.xaml
    /// </summary>
    public partial class ProfesorStudenti : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public ProfesorDTO selectedProfesor;
        private PredmetController predmetController;
        private StudentPredmetController studentPredmetController;
        private StudentController studentController;
        public StudentDTO student;
        public ProfesorStudenti(ProfesorDTO selectedProfesor,
                        PredmetController predmetController,
                        StudentPredmetController studentPredmetController,
                        StudentController studentController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
            this.selectedProfesor = selectedProfesor;
            //predmetController = new PredmetController();
            //studentController = new StudentController();
            //studentPredmetController = new StudentPredmetController();
            this.predmetController = predmetController;
            this.studentController = studentController;
            this.studentPredmetController = studentPredmetController;

            Studenti = new ObservableCollection<StudentDTO>();
            UcitajStudenteZaProfesora(selectedProfesor); 
        }
        private void UcitajStudenteZaProfesora(ProfesorDTO selectedProfesor)
        {
            Studenti.Clear();

            var sviPredmeti = predmetController.DobaviSvePredmete();
            var predmetiProfesora = sviPredmeti
                .Where(p => p.Profesor != null && p.Profesor.ProfId == selectedProfesor.ProfId)
                .ToList();

            var sviStudentPredmeti = studentPredmetController.DobaviSveStudentPredmete();
            var sviStudenti = studentController.GetAllStudent();
            var paroviStudentPredmet = sviStudentPredmeti
                .Where(sp => predmetiProfesora.Any(p => p.PredmetId == sp.IdPredmeta))
                .ToList();

            foreach (var sp in paroviStudentPredmet)
            {
                var student = sviStudenti.FirstOrDefault(s => s.StudentId == sp.IdStudenta);
                if (student != null)
                {
                    var predmet = predmetiProfesora.FirstOrDefault(p => p.PredmetId == sp.IdPredmeta);

                    if (predmet != null)
                    {
                        var dto = new StudentDTO(student, student.Indeks, student.Adresa);


                        dto.PredmetiKodProfesora = predmet.Naziv;  

                        Studenti.Add(dto);
                    }
                }
            }
        }
        private void PretraziDugme_Click(object sender, RoutedEventArgs e)
        {


            PretraziDugmeStudent();

        }

        private void PretraziDugmeStudent()
        {
            string tekst = PretragaTextBox.Text.Trim(); // TextBox za pretragu
            if (string.IsNullOrWhiteSpace(tekst))
            {
                StudentiDataGrid.ItemsSource = Studenti;
                return;
            }

            string[] delovi = tekst.Split(',')
                .Select(s => s.Trim().ToLower())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();

            IEnumerable<StudentDTO> rezultat = Studenti;

            if (delovi.Length == 1)
            {
                rezultat = Studenti.Where(s => s.Prezime.ToLower().Contains(delovi[0]));
            }
            else if (delovi.Length == 2)
            {
                rezultat = Studenti.Where(s =>
                    s.Prezime.ToLower().Contains(delovi[0]) &&
                    s.Ime.ToLower().Contains(delovi[1]));
            }
            else if (delovi.Length == 3)
            {
                rezultat = Studenti.Where(s =>
                    s.printIndex.ToLower().Contains(delovi[0]) &&
                    s.Ime.ToLower().Contains(delovi[1]) &&
                    s.Prezime.ToLower().Contains(delovi[2]));
            }

            StudentiDataGrid.ItemsSource = new ObservableCollection<StudentDTO>(rezultat);
        }

    }
}
