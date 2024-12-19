using CLI.Controller;
using GUI.DTO;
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
using CLI.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for UpdateStudent.xaml
    /// </summary>
    public partial class UpdateStudent : Window
    {



         public MainWindow SelectedStudent { get; set; }
         public string prezime;
         public string ime;
         public DateOnly datumRodjenja;
         public string kontaktTelefon;
         public int adresaId;
         public string ulica;
         public string broj;
         public string grad;
         public string drzava;
         public Adresa adresa;
         public int indeksId;
         public string oznakaSmjera;
         public int brojUpisa;
         public int godinaUpisa;
         public int Espb;
         public DateTime dateTime { get; set; }
         public string Email;
         public Indeks indeks;

        public int Id;
        public Status statusStudenta{ get; set; }    
       

        private Student studentObjekat = new Student();

        public event PropertyChangedEventHandler? PropertyChanged;
        //****
        public StudentDTO Student { get; set; }

        private StudentController studentController;

        private AdresaController adresaController;

        private IndeksController indeksController;
        public List<Status> Statusi { get; set; } = Enum.GetValues(typeof(Status)).Cast<Status>().ToList();

       // public static IEnumerable<Status> Statusi => Enum.GetValues(typeof(Status)).Cast<Status>();


       


        public UpdateStudent(StudentController studentController,StudentDTO selectedStudent,AdresaController adresaController,IndeksController indeksController)
        {
            InitializeComponent();
            DataContext = this;
            Student = new StudentDTO();

            ime = this.Student.Ime;
            prezime = this.Student.Prezime;
            Email = this.Student.EmailAdresa;
            Id = this.Student.Id;
            this.datumRodjenja = new DateOnly(datumRodjenja.Year, datumRodjenja.Month, datumRodjenja.Day);
            kontaktTelefon = this.Student.KontaktTelefon;

            Statusi = new List<Status>();
            Statusi.Add(Status.B); 
            Statusi.Add(Status.S); 

            statusStudenta = this.Student.Status;

            indeksId = this.Student.IndeksId;
            oznakaSmjera = this.Student.OznakaSmjera;
            brojUpisa = this.Student.BrojUpisa;
            godinaUpisa = this.Student.GodinaUpisa;
            Indeks indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);

            adresaId = this.Student.AdresaId;
            ulica = this.Student.Ulica;
            broj = this.Student.Broj;
            grad = this.Student.Grad;
            drzava = this.Student.Drzava;
            Adresa adresa = new Adresa(adresaId, ulica, broj, grad, drzava);

            this.studentController = studentController;
            this.adresaController = adresaController;
            this.indeksController = indeksController;

            Student = selectedStudent;

        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            studentController.Delete(Student.Id);
            Close();
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (Student.IsValid)
            {
                adresaController.Update(Student.ToAdresa());
                indeksController.Update(Student.ToIndeks());
                studentController.Update(Student.ToStudent());


                Close();
            }
            else
            {
                MessageBox.Show("Student can not be updated. Not all fields are valid.");

            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            studentController.Update(Student.ToStudent());
            Close();
        }
    }
}
