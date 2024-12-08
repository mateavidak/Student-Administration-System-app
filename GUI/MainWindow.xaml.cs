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
    public partial class MainWindow : Window,IObserver
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public ObservableCollection<PredmetDTO> Predemti { get; set; }

        public ProfesorDTO? SelectedProfesor { get; set; }
        public StudentDTO?SelectedStudent { get; set; }

        public PredmetDTO? SelectedPredmet { get; set; }

        private ProfesorController ProfesorController { get; set; }
        private StudentController StudentController { get; set; }
        private PredmetController PredmetController { get; set; }

        private StudentDAO studentDao { get; set; }


        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Profesori = new ObservableCollection<ProfesorDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            //ProfesorController=new ProfesorController();
            //StudentController = new StudentController();
           // studentDao = new StudentDAO();
           // studentDao.StudentSubject.Subscribe(this);
           Update();
        }

        public void Update()
        {

        }

        private void Add_Click(object sender, RoutedEventArgs e) //add, dodavanje za NEWW
        {
            
            if (TabControl.Name == "ProfesoriDataGrid")
            {
                AddProfesor addProfessorWindow = new AddProfesor(ProfesorController);
                addProfessorWindow.Show();
            }
            else if (TabControl.Name == "StudentiDataGrid")
            {
                AddStudent addStudent = new AddStudent(StudentController);
                addStudent.Show();
            }else if (TabControl.Name =="PredmetiDataGrid")
            {
                AddPredmet addPredmet = new AddPredmet(PredmetController);
                addPredmet.Show();
            }
            

        }


        private void Save_Click(object sender, RoutedEventArgs e) 
        {
            StudentController.Save();
           // ProfesorController.Save();
           // PredmetController.Save();

        }



     

   

     

       
       

        private void Close_Click()
        {

        }

   

        private void Delete_Click()
        {

        }

       

       



    }
}
