using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using GUI.DTO;
using CLI.Controller;
using CLI.Model;
using GUI.Localization;

namespace GUI.View
{
    public partial class AddStudent : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public StudentDTO Student { get; set; }

        private StudentController studentController;
        private IndeksController indeksController;
        private AdresaController adresaController;


      

        public static IEnumerable<Status> Statusi => Enum.GetValues(typeof(Status)).Cast<Status>();

        public AddStudent(StudentController studentController,IndeksController indeksController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
            Student = new StudentDTO();
            this.studentController = studentController;
            this.indeksController = indeksController;
            this.adresaController = adresaController;
          
        }



        private void Add_Click(object sender, RoutedEventArgs e)
        {

         
            if (Student.IsValid)
            {

                indeksController.Add(Student.ToIndeks());
                adresaController.Add(Student.ToAdresa());
                studentController.Add(Student.ToStudent());
                Close();
            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Student ne može biti kreiran. Nisu sva polja validna.");
                }
                else
                {
                    MessageBox.Show("Student can not be created. Not all fields are valid.");
                }
            }
        }


       


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        
    }
}
