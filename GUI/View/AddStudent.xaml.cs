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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddStudent.xaml
    /// </summary>
    public partial class AddStudent : Window
    {
        public StudentDTO Student { get; set; }

        private StudentController studentController;
        private IndeksController indeksController;
        private AdresaController adresaController;


        //  public List<string> Statusi { get; set; } = new List<string> { "B", "S" };

        public static IEnumerable<Status> Statusi => Enum.GetValues(typeof(Status)).Cast<Status>();

        public AddStudent(StudentController studentController,IndeksController indeksController, AdresaController adresaController)
        {
            InitializeComponent();
            DataContext = this;
            Student = new StudentDTO();
            this.studentController = studentController;
            this.indeksController = indeksController;
            this.adresaController = adresaController;
          
        }



        private void Add_Click(object sender, RoutedEventArgs e)
        {

           // indeksController.Add(Student.ToIndeks());
           // adresaController.Add(Student.ToAdresa());
            //studentController.Add(Student.ToStudent());

           
          //  Close();
             //ZA VALIDACIJU
            if (Student.IsValid)
            {

                indeksController.Add(Student.ToIndeks());
                adresaController.Add(Student.ToAdresa());
                studentController.Add(Student.ToStudent());
                Close();
            }
            else
            {
                MessageBox.Show("Student can not be created. Not all fields are valid.");
            }
        }


       


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        
    }
}
