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

        public AddStudent(StudentController studentController)
        {
            InitializeComponent();
            DataContext = this;
            Student = new StudentDTO();
            this.studentController = studentController;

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


        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            studentController.Delete(Student.Id);
            Close();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            studentController.Update(Student.ToStudent());
            Close();
        }

        
    }
}
