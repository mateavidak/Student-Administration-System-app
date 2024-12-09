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
    public partial class MainWindow : Window,IObserver
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public ObservableCollection<KatedraDTO> Katedre { get; set; }

        public ProfesorDTO? SelectedProfesor { get; set; }
        public StudentDTO?SelectedStudent { get; set; }

        public PredmetDTO? SelectedPredmet { get; set; }

        public KatedraDTO? SelectedKatedra { get; set; }

        private ProfesorController ProfesorController { get; set; }
        private StudentController StudentController { get; set; }
        private PredmetController PredmetController { get; set; }

        private KatedraController KatedraController { get; set; }       

        public MainViewModel ViewModel { get; }
        private StudentDAO studentDao { get; set; }


        public MainWindow()
        {

            Profesori = new ObservableCollection<ProfesorDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            Predmeti = new ObservableCollection<PredmetDTO>();

            ProfesorController = new ProfesorController();
            StudentController = new StudentController();
            PredmetController = new PredmetController();
            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            StudentController.Subscribe(this);
            ProfesorController.Subscribe(this);
            PredmetController.Subscribe(this);
            //AdresaController.Subscribe(this);
            SetInitialWindowSize();

            DataContext = this;
            InitializeComponent();     

           this.Focus();


           
            Update();



        }

        private void SetInitialWindowSize()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            double targetWidth = screenWidth * 0.75;
            double targetHeight = screenHeight * 0.75;

            Width = targetWidth;
            Height = targetHeight;
        }

        public void Update()
        {
            Profesori.Clear();
            foreach (Profesor profesor in ProfesorController.GetAllProfesori()) Profesori.Add(new ProfesorDTO(profesor));

            Predmeti.Clear();
            foreach (Predmet predmet in PredmetController.GetAllPredmeti()) Predmeti.Add(new PredmetDTO(predmet));

            Studenti.Clear();



            foreach (Student student in StudentController.GetAllStudent())
            {
              


                Studenti.Add(new StudentDTO(student));


            }
           // Katedre.Clear();
           // foreach (Katedra katedra in katedraController.GetAllKatedra()) Katedre.Add(new KatedraDTO(katedra));
        }
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                ViewModel.CurrentTab = selectedTab.Header.ToString();
            }
        }
       
        private void Add_Click(object sender, RoutedEventArgs e) //add, dodavanje za NEWW
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                // U zavisnosti od selektovanog taba, otvori odgovarajući prozor
                if (selectedTab.Header.ToString() == "Studenti")
                {
                    AddStudent addStudentWindow = new AddStudent(StudentController);
                    addStudentWindow.Show();
                }
                else if (selectedTab.Header.ToString() == "Profesori")
                {
                    AddProfesor addProfesorWindow = new AddProfesor(ProfesorController);
                    addProfesorWindow.Show();   
                }
                else if (selectedTab.Header.ToString() == "Predmeti")
                {
                    AddPredmet addPredmetWindow = new AddPredmet(PredmetController);
                    addPredmetWindow.Show();    

                }
            }


        }


        private void Save_Click(object sender, RoutedEventArgs e) 
        {
            StudentController.Save();
            ProfesorController.Save();
            PredmetController.Save();

        }



        //open

        private void Katedre_Open(object sender, RoutedEventArgs e)
        {
            KatedraProzor katedra = new KatedraProzor(KatedraController);
            katedra.Show();
            Update();
        }

        private void Studenti_Open(object sender, RoutedEventArgs e)
        {
            TabControl.SelectedItem = TabControl.Items
         .Cast<TabItem>()
         .FirstOrDefault(tab => tab.Header.ToString() == "Studenti");
        }

        private void Profesori_Open(object sender, RoutedEventArgs e)
        {
            TabControl.SelectedItem = TabControl.Items
         .Cast<TabItem>()
         .FirstOrDefault(tab => tab.Header.ToString() == "Profesori");
        }

        private void Predmeti_Open(object sender, RoutedEventArgs e)
        {
            TabControl.SelectedItem = TabControl.Items
        .Cast<TabItem>()
        .FirstOrDefault(tab => tab.Header.ToString() == "Predmeti");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }


        //update

        private void Update_Click(object sender, RoutedEventArgs e) 
        {
            if (TabControl.SelectedIndex == 0)
            {
                if (SelectedProfesor != null)
                {
                    UpdateProfesor updateProfesor = new UpdateProfesor(SelectedProfesor, ProfesorController);
                    updateProfesor.Show();
                }
                else
                {
                    MessageBox.Show("Izaberite profesora kojeg cete da azurirate!");
                }
            }
            else if (TabControl.SelectedIndex == 1)
            {
                if (SelectedStudent != null)
                {

                    UpdatePredmet updatePredmet = new UpdatePredmet(SelectedPredmet);
                    updatePredmet.Show();
                }
                else
                {
                    MessageBox.Show("Izaberite predmet kojeg cete da azurirate!");
                }
            }
            else if (TabControl.SelectedIndex == 2)
            {
                if (SelectedPredmet != null)
                {
                    UpdateStudent updateStudent = new UpdateStudent(StudentController, SelectedStudent);
                    updateStudent.Show();
                    
                }
                else
                {
                    MessageBox.Show("Izaberite studenta koji cete da azurirate!");
                }
            }
            
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            About about = new About();
            about.Show();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)

        {

            if (TabControl.SelectedItem is TabItem selectedTab)
            {

               if (selectedTab.Header.ToString() == "Profesori")
                {
                    if (SelectedProfesor == null)
                    {

                            MessageBox.Show("Izaberite profesora kojeg cete da obrisete!");
                   
                    }
                    else
                    {
                        string messageprof = "";
                        string title = "";
                   
                        MessageBoxResult result =
                         MessageBox.Show(messageprof, title,
               MessageBoxButton.OKCancel);

                        if (result == MessageBoxResult.OK)
                        {

                            ProfesorController.Delete(SelectedProfesor.ProfId);
                        }

                        else
                        { }

                    }
                }
                else if (selectedTab.Header.ToString() == "Studenti")
                {
                    if (SelectedStudent == null)
                    {
                       
                            MessageBox.Show("Izaberite studenta kojeg cete da obrisete!");
                        
                    }

                    else
                    {
                        string message = "";
                        string title = "";
                        
                            message = "Da li ste sigurni da zelite da obrisete studenta?";
                            title = "Brisanje studenta";
                    
                        MessageBoxResult result =
                             MessageBox.Show(message, title,
                   MessageBoxButton.OKCancel);

                        if (result == MessageBoxResult.OK)
                        {
                            StudentController.Delete(SelectedStudent.Id);
                        }

                    }
                }

                else if (selectedTab.Header.ToString() == "Predmeti")

                    {
                        if (SelectedPredmet == null)
                    {
                      
                            MessageBox.Show("Izaberite predmet koji cete da obrisete!");
                       
                    }
                    else
                    {
                        string message = "";
                        string title = "";
                       
                            message = "Da li ste sigurni da zelite da obrisete predmet?";
                            title = "Brisanje predmeta";
                      

                        MessageBoxResult result =
                         MessageBox.Show(message, title,
               MessageBoxButton.OKCancel);

                        if (result == MessageBoxResult.OK)
                        {
                            PredmetController.Delete(SelectedPredmet.PredmetId);
                        }

                        else
                        { }
                    }
                }
            }
        }

       

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.N))
                Add_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D))
                Delete_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.R))
                Update_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.S))
                Save_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.W))
                Close_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.A))
                About_Click(sender, e);
        }
        private void PretraziDugme_Click(object sender, RoutedEventArgs e)
        {
                TabItem ti = TabControl.SelectedItem as TabItem;  // Dobijamo trenutno selektovani TabItem

            //    // Ako je selektovan tab "Profesori"
            //    if (ti != null && ti.Name != null && ti.Name == "Profesori")
            //    {
            //        if (Pretraži.Text.Length == 0)
            //        {
            //            // Ako je tekst pretrage prazan, ponovo učitavamo sve profesore
            //            UpdateProfesori();  // Pozovi metodu koja učitava sve profesore
            //        }
            //        else
            //        {
            //            Profesori.Clear();
            //            List<Profesor>? profesori = ProfesorController.GetProfesorByText(Pretraži.Text); // Pretražujemo profesore
            //            if (profesori != null)
            //            {
            //                foreach (Profesor profesor in profesori)
            //                    Profesori.Add(new ProfesorDTO(profesor));  // Dodajemo rezultate u listu
            //            }
            //        }
            //    }
               // Ako je selektovan tab "Studenti"
                if (ti != null && ti.Name != null && ti.Name == "Studenti")
                {
                    if (Pretraži.Text.Length == 0)
                    {
                        // Ako je tekst pretrage prazan, ponovo učitavamo sve studente
                        UpdateStudenti();  // Pozovi metodu koja učitava sve studente
                    }
                    else
                    {
                        Studenti.Clear();
                        List<Student>? studenti = StudentController.GetStudentByText(Pretraži.Text); // Pretražujemo studente
                        if (studenti != null)
                        {
                            foreach (Student student in studenti)
                                Studenti.Add(new StudentDTO(student));  // Dodajemo rezultate u listu
                        }
                    }
                }
            //    /*
            // Ako je selektovan tab "Predmeti"
            /*else if (ti != null && ti.Name != null && ti.Name == "Predmeti")
            {
                if (Pretraži.Text.Length == 0)
                {
                    // Ako je tekst pretrage prazan, ponovo učitavamo sve predmete
                    UpdatePredmeti();  // Pozovi metodu koja učitava sve predmete
                }
                else
                {
                    Predmeti.Clear();
                    List<Predmet>? predmeti = PredmetController.GetSubjectsByText(Pretraži.Text); // Pretražujemo predmete
                    if (predmeti != null)
                    {
                        foreach (Predmet predmet in predmeti)
                            Predmeti.Add(new PredmetDTO(predmet));  // Dodajemo rezultate u listu
                    }
                }
            }*/
        }

        private void UpdateProfesori()
        {
            Profesori.Clear();
            List<Profesor>? profesori = ProfesorController.GetAllProfesori(); // Metoda koja vraća sve profesore
            if (profesori != null)
            {
                foreach (Profesor profesor in profesori)
                    Profesori.Add(new ProfesorDTO(profesor));  // Dodajemo profesore u DTO listu
            }
        }

        private void UpdateStudenti()
        {
            Studenti.Clear();
            List<Student>? studenti = StudentController.GetAllStudent(); // Metoda koja vraća sve studente
            if (studenti != null)
            {
                foreach (Student student in studenti)
                    Studenti.Add(new StudentDTO(student));  // Dodajemo studente u DTO listu
            }
        }

        private void UpdatePredmeti()
        {
            Predmeti.Clear();
            List<Predmet>? predmeti = PredmetController.GetAllPredmeti(); // Metoda koja vraća sve predmete
            if (predmeti != null)
            {
                foreach (Predmet predmet in predmeti)
                    Predmeti.Add(new PredmetDTO(predmet));  // Dodajemo predmete u DTO listu
            }
        }





    }
}
