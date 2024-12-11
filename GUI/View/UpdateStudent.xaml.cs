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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for UpdateStudent.xaml
    /// </summary>
    public partial class UpdateStudent : Window
    {
        public StudentDTO Student { get; set; }

        private StudentController studentController;

        private AdresaController adresaController;

        private IndeksController indeksController;
        public List<string> Statusi { get; set; } = new List<string> { "B", "S" };


        public UpdateStudent(StudentController studentController,StudentDTO selectedStudent)
        {
            InitializeComponent();
            DataContext = this;
            Student = new StudentDTO();
            this.studentController = studentController;
           // this.adresaController = adresaController;
           // this.indeksController = indeksController;

            Student = selectedStudent;

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

            studentController.Add(Student.ToStudent());
            Close();
            /* ZA VALIDACIJU
            if (Student.IsValid)
            {
                vehiclesController.Add(Vehicle.ToVehicle());
                Close();
            }
            else
            {
                MessageBox.Show("Vehicle can not be created. Not all fields are valid.");
            }*/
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
            //adresaController.Update(Student.ToAdresa());
           // indeksController.Update(Student.ToIndeks());
            studentController.Update(Student.ToStudent());


            Close();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            studentController.Update(Student.ToStudent());
            Close();
        }
    }
}
