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
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using System.ComponentModel;


namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _currentTime;
        private DispatcherTimer _timer;

        public string CurrentTime
        {
            get => _currentTime;
            set
            {
                _currentTime = value;
                OnPropertyChanged();
            }
        }

        private string _currentTab;

        public string CurrentTab
        {
            get => _currentTab;
            set
            {
                if (_currentTab != value)
                {
                    _currentTab = $"|   Trenutni tab -> {value}";
                    OnPropertyChanged();
                }
            }
        }

        public MainViewModel()
        {
            // Inicijalizacija tajmera
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // Postavi inicijalno vreme
            CurrentTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            CurrentTab = "Profesori"; // Pretpostavimo da je inicijalni tab "Profesori"
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            CurrentTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public partial class MainWindow : Window
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ObservableCollection<StudentDTO> Studenti { get; set; }

        public ProfesorDTO SelectedProfesor { get; set; }
        public StudentDTO SelectedStudent { get; set; }

        private ProfesorController ProfesorController { get; set; }
        private StudentController StudentController { get; set; }

        public MainViewModel ViewModel { get; }


        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Profesori = new ObservableCollection<ProfesorDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            // ProfesorController=new ProfesorController();
            //StudentController = new StudentController();
            ViewModel = new MainViewModel();
            DataContext = ViewModel;
        }
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                ViewModel.CurrentTab = selectedTab.Header.ToString();
            }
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
