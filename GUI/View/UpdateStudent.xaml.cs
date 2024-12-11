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



        // public MainWindow SelectedStudent { get; set; }
        // public string prezime;
        // public string ime;
        // public DateOnly datumRodjenja;
        // public string kontaktTelefon;
        // public int adresaId;
        // public string ulica;
        // public string broj;
        // public string grad;
        // public string drzava;
        // public Adresa adresa;
        // public int indeksId;
        // public string oznakaSmjera;
        // public int brojUpisa;
        // public int godinaUpisa;
        // public int Espb;
        // public DateTime dateTime { get; set; }
        // public string Email;
        // public Indeks indeks;

        //public int Id;
    

      

       

        private Student studentObjekat = new Student();

        public event PropertyChangedEventHandler? PropertyChanged;
        //****
        public StudentDTO Student { get; set; }

        private StudentController studentController;

        private AdresaController adresaController;

        private IndeksController indeksController;
        public List<string> Statusi { get; set; } = new List<string> { "B", "S" };

        public UpdateStudent(StudentController studentController,  StudentDTO SelectedStudent, IndeksController indeksController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            this.studentController = studentController;
            this.indeksController = indeksController;
            this.adresaController = adresaController;

            Student = SelectedStudent;
            studentObjekat = SelectedStudent.ToStudent();

            txtGodinaStudija.Text = SelectedStudent.TrenutnaGodinaStudija.ToString();

           // ddlStatus.Items.Add("B");
            //ddlStatus.Items.Add("S");


            txtIme.Text = SelectedStudent.Ime;
            txtPrezime.Text = SelectedStudent.Prezime;
            txtEmail.Text = SelectedStudent.EmailAdresa;
            txtDatum.Text = SelectedStudent.DatumRodjenja.ToString("dd.MM.yyyy");

            txtUlica.Text = SelectedStudent.Ulica;
            txtBroj.Text = SelectedStudent.Broj;
            txtGrad.Text = SelectedStudent.Grad;
            txtDrzava.Text = SelectedStudent.Drzava;
                     

            txtTelefon.Text = SelectedStudent.KontaktTelefon.ToString();
            txtOznakaSmera.Text = SelectedStudent.OznakaSmjera;
            txtBrojUpisa.Text = SelectedStudent.BrojUpisa.ToString();
            txtGodinaUpisa.Text = SelectedStudent.GodinaUpisa.ToString();
            
            ddlStatus.SelectedItem = (SelectedStudent.Status == 0 ? "B" : "S");

            //Update();

           
        }

     
        //public UpdateStudent(StudentController studentController,StudentDTO selectedStudent,AdresaController adresaController,IndeksController indeksController)
        //{
        //    InitializeComponent();
        //    DataContext = this;
        //    Student = new StudentDTO();

        //    ime = this.Student.Ime;
        //    prezime = this.Student.Prezime;
        //    Email = this.Student.EmailAdresa;
        //    Id = this.Student.Id;
        //    this.datumRodjenja = new DateOnly(datumRodjenja.Year, datumRodjenja.Month, datumRodjenja.Day);
        //    kontaktTelefon = this.Student.KontaktTelefon;

        //    indeksId = this.Student.IndeksId;
        //    oznakaSmjera = this.Student.OznakaSmjera;
        //    brojUpisa = this.Student.BrojUpisa;
        //    godinaUpisa = this.Student.GodinaUpisa;
        //    Indeks indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);

        //    adresaId = this.Student.AdresaId;
        //    ulica = this.Student.Ulica;
        //    broj = this.Student.Broj;
        //    grad = this.Student.Grad;
        //    drzava = this.Student.Drzava;
        //    Adresa adresa = new Adresa(adresaId, ulica, broj, grad, drzava);



        //    DataContext = this;

        //    this.studentController = studentController;
        //    this.adresaController = adresaController;
        //    this.indeksController = indeksController;

        //    Student = selectedStudent;

        //}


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
            if (txtIme.Text != "" && txtPrezime.Text != "" && txtDatum.Text != "" && txtUlica.Text != "" && txtBroj.Text != "" && txtGrad.Text != "" && txtDrzava.Text != "" && txtEmail.Text != ""
                && txtTelefon.Text != "" && txtOznakaSmera.Text != "" && txtBrojUpisa.Text != "" && txtGodinaUpisa.Text != "" && txtGodinaStudija.Text != "" && ddlStatus.Text != "")
            {

                Student.Ime = txtIme.Text;
                Student.Prezime = txtPrezime.Text;
                Student.DatumRodjenja = DateTime.ParseExact(txtDatum.Text, "dd.MM.yyyy", null);
                Student.Ulica = txtUlica.Text;
                Student.Broj = txtBroj.Text;
                Student.Grad = txtGrad.Text;
                Student.Drzava = txtDrzava.Text;
                //studentController.UpdateAdresa(adresaObjekat);
                //student.Adresa_Stanovanja = adresaPrikaz.Id; //student.Adresa_Stanovanja je u ovom slucaju int jer smo ga tako oznacili u DTO

                Student.EmailAdresa = txtEmail.Text;
                Student.KontaktTelefon = txtTelefon.Text;

                Student.OznakaSmjera = txtOznakaSmera.Text;
                Student.brojUpisa = int.Parse(txtBrojUpisa.Text);
                Student.GodinaUpisa = int.Parse(txtGodinaUpisa.Text);
                
                
                Student.TrenutnaGodinaStudija = int.Parse(txtGodinaStudija.Text);
                Student.Status = (Status)(ddlStatus.Text.Equals("Budzet") ? 0 : 1);


              


                studentController.Update(Student.ToStudent());
                adresaController.Update(Student.ToAdresa());
                indeksController.Update(Student.ToIndeks());

                Close();
            }
            else
            {
                MessageBox.Show("Ne sme biti praznih polja", "Info");
            }
        }
        //private void SaveChanges_Click(object sender, RoutedEventArgs e)
        //{

        //    adresaController.Update(Student.ToAdresa());
        //    indeksController.Update(Student.ToIndeks());
        //    studentController.Update(Student.ToStudent());


        //    Close();
        //}

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            studentController.Update(Student.ToStudent());
            Close();
        }
    }
}
