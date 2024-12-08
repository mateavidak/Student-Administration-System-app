using CLI.Controller;
using GUI.View;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using CLI.Observer;
using GUI.DTO;
using CLI.Model;
using CLI.DAO;


namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ObservableCollection<StudentDTO> Studenti { get; set; }

        public ProfesorDTO SelectedProfesor { get; set; }
        public StudentDTO SelectedStudent { get; set; }

        private ProfesorController ProfesorController { get; set; }
        private StudentController StudentController { get; set; }



        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Profesori = new ObservableCollection<ProfesorDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            ProfesorController=new ProfesorController();
            StudentController = new StudentController();
        }

        private void Add_Click(object sender, RoutedEventArgs e) //add, dodavanje
        {
            ;
            if (TabControl.Name == "ProfesoriDataGrid")
            {
                AddProfesor addProfessorWindow = new AddProfesor(ProfesorController);
                addProfessorWindow.ShowDialog();
            }
            else if (TabControl.Name == "StudentiDataGrid")
            {
                AddStudent addStudent = new AddStudent(StudentController);
                addStudent.ShowDialog();
            }
            

        }

        private void Save_Click() 
        {

        }

        private void Open_Click()
        {

        }

        private void Studenti_Click()
        {

        }

        private void Predmeti_Click()
        {

        }

        private void Profesori_Click()
        {

        }

        private void Katedre_Click()
        {

        }

        private void Close_Click()
        {

        }

        private void Edit_Click()
        {

        }

        private void Delete_Click()
        {

        }

        private void Help_Click()
        {

        }

       



    }
}
