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
using System.Net;
using System.Diagnostics.Contracts;
using System.DirectoryServices;
using System.Diagnostics;



namespace GUI
{
  
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _currentTime;
        private DispatcherTimer _timer;
        public MainViewModel ViewModel { get; set; }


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

        public ObservableCollection<OceneNaIspituDTO> OceneNaIspitu{ get; set; }



        public ProfesorDTO? SelectedProfesor { get; set; }
        public StudentDTO?SelectedStudent { get; set; }

        public PredmetDTO? SelectedPredmet { get; set; }

        public KatedraDTO? SelectedKatedra { get; set; }


        private ProfesorController ProfesorController { get; set; }
        private StudentController StudentController { get; set; }
        private PredmetController PredmetController { get; set; }

        private IndeksController IndeksController { get; set; }

        private KatedraController KatedraController { get; set; }  
        private OceneNaIspituController OceneNaIspituController { get; set; }
        
        private AdresaController AdresaController { get; set; }
        private StudentPredmetController StudentPredmetController { get; set; }

        public MainViewModel ViewModel { get; }
        private StudentDAO studentDao { get; set; }


        public MainWindow()
        {

            Profesori = new ObservableCollection<ProfesorDTO>();
            Studenti = new ObservableCollection<StudentDTO>();
            Predmeti = new ObservableCollection<PredmetDTO>();
            OceneNaIspitu = new ObservableCollection<OceneNaIspituDTO>();

            ProfesorController = new ProfesorController();
            StudentController = new StudentController();
            PredmetController = new PredmetController();
            IndeksController = new IndeksController();
            AdresaController = new AdresaController();
            KatedraController = new KatedraController();
            StudentPredmetController = new StudentPredmetController();
            OceneNaIspituController = new OceneNaIspituController();

            ViewModel = new MainViewModel();
           // DataContext = ViewModel;

            StudentController.Subscribe(this);
            ProfesorController.Subscribe(this);
            PredmetController.Subscribe(this);
            IndeksController.Subscribe(this);
            AdresaController.Subscribe(this);
            OceneNaIspituController.Subscribe(this);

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

            foreach (Profesor profesor in ProfesorController.GetAllProfesori())
            {
                Adresa adresa = AdresaController.getAddressById(profesor.Adresa.AdresaId);
                Profesori.Add(new ProfesorDTO(profesor, adresa));
            }
            
            Predmeti.Clear();
            foreach (Predmet predmet in PredmetController.DobaviSvePredmete()) Predmeti.Add(new PredmetDTO(predmet));
            /*OceneNaIspitu.Clear(); 
            var sveOcene = OceneNaIspituController.GetAllOcjenaNaIspitu();

            foreach (var ocena in sveOcene)
            {
                OceneNaIspitu.Add(new OceneNaIspituDTO(ocena));
            }*/
            
            Studenti.Clear();
            foreach (Student student in StudentController.GetAllStudent())
            {
                Indeks indeks = IndeksController.getIndexById(student.Indeks.IndeksId);
                Adresa adresa = AdresaController.getAddressById(student.Adresa.AdresaId);

                Studenti.Add(new StudentDTO(student, indeks, adresa));
            }
        }




        
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                ViewModel.CurrentTab = selectedTab.Header.ToString();
            }
        }
       
        private void Add_Click(object sender, RoutedEventArgs e) 
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
               
                if (selectedTab.Header.ToString() == "Studenti")
                {
                    AddStudent addStudentWindow = new AddStudent(StudentController,IndeksController,AdresaController);
                    addStudentWindow.ShowDialog();
                }
                else if (selectedTab.Header.ToString() == "Profesori")
                {
                    AddProfesor addProfesorWindow = new AddProfesor(ProfesorController, AdresaController);
                    addProfesorWindow.ShowDialog();   
                }
                else if (selectedTab.Header.ToString() == "Predmeti")
                {
                    AddPredmet addPredmetWindow = new AddPredmet(PredmetController);
                    addPredmetWindow.ShowDialog();    

                }
            }


        }


        private void Save_Click(object sender, RoutedEventArgs e) 
        {
            StudentController.Save();
            ProfesorController.Save();
            PredmetController.Save();

        }

        private void Katedre_Open(object sender, RoutedEventArgs e)
        {
            KatedraProzor katedra = new KatedraProzor(KatedraController,ProfesorController);
            katedra.ShowDialog();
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


        private void Update_Click(object sender, RoutedEventArgs e) 
        {
            if (TabControl.SelectedIndex == 0)
            {
                if (SelectedProfesor != null)
                {
                    UpdateProfesor updateProfesor = new UpdateProfesor(ProfesorController, SelectedProfesor, AdresaController, PredmetController);
                    updateProfesor.ShowDialog();
                    Update();
                }
                else
                {
                    MessageBox.Show("Izaberite profesora kojeg cete da azurirate!");
                }
            }
            else if (TabControl.SelectedIndex == 1)
            {
                if (SelectedPredmet != null)
                {

                    UpdatePredmet updatePredmet = new UpdatePredmet(SelectedPredmet,PredmetController,ProfesorController);
                    updatePredmet.ShowDialog();
                    Update();
                }
                else
                {
                    MessageBox.Show("Izaberite predmet kojeg cete da azurirate!");
                }
            }
            else if (TabControl.SelectedIndex == 2)
            {
                if (SelectedStudent != null)
                {

                    UpdateStudent updateStudent = new UpdateStudent(StudentController, SelectedStudent, AdresaController, IndeksController);
                    updateStudent.ShowDialog();
                    Update();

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
            about.ShowDialog();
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
                        string message = "";
                        string title = "";
                        message = "Da li ste sigurni da zelite da obrisete profesora?";
                        title = "Brisanje profesora";

                        MessageBoxResult result =
                         MessageBox.Show(message, title,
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

            TabItem selectedTab = TabControl.SelectedItem as TabItem;

            if (selectedTab != null)
            {
                if (selectedTab.Header.ToString() == "Studenti" || selectedTab.Header.ToString() == "Students")

                {
                    PretraziDugmeStudent();
                }

               else if (selectedTab.Header.ToString() == "Profesori" || selectedTab.Header.ToString() == "Professors")
                {
                    PretraziDugmeProfesor();
                }
                else if (selectedTab.Header.ToString() == "Predmeti" || selectedTab.Header.ToString() == "Subjects")
                {
                    PretraziDugmePredmet();
                }
            }

        }
        private void Pretrazi_TextChanged(object sender, TextChangedEventArgs e)
        {
            TabItem selectedTab = TabControl.SelectedItem as TabItem;

            if (selectedTab != null)
            {
                if (selectedTab.Header.ToString() == "Studenti" || selectedTab.Header.ToString() == "Students")

                {
                    PretraziDugmeStudent();
                }

                else if (selectedTab.Header.ToString() == "Profesori" || selectedTab.Header.ToString() == "Professors")
                {
                    PretraziDugmeProfesor();
                }
                else if (selectedTab.Header.ToString() == "Predmeti" || selectedTab.Header.ToString() == "Subjects")
                {
                    PretraziDugmePredmet();
                }
            }
        }

        
        private void PretraziDugmeStudent()


        {
            string tekst = Pretraži.Text.Trim(); // TextBox za pretragu
            if (string.IsNullOrWhiteSpace(tekst))
            {
                StudentiDataGrid.ItemsSource = Studenti;
                return;
            }

            string[] delovi = tekst.Split(',')
                .Select(s => s.Trim().ToLower())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();

            IEnumerable<StudentDTO> rezultat = Studenti;

            if (delovi.Length == 1)
            {
                rezultat = Studenti.Where(s => s.Prezime.ToLower().Contains(delovi[0]));
            }
            else if (delovi.Length == 2)
            {
                rezultat = Studenti.Where(s =>
                    s.Prezime.ToLower().Contains(delovi[0]) &&
                    s.Ime.ToLower().Contains(delovi[1]));
            }
            else if (delovi.Length == 3)
            {
                rezultat = Studenti.Where(s =>
                    s.printIndex.ToLower().Contains(delovi[0]) &&
                    s.Ime.ToLower().Contains(delovi[1]) &&
                    s.Prezime.ToLower().Contains(delovi[2]));
            }

            StudentiDataGrid.ItemsSource = new ObservableCollection<StudentDTO>(rezultat);
        }
        
        /*
        private void PretraziDugmeStudent()
        {
            string tekst = Pretraži.Text.Trim();

            if (string.IsNullOrWhiteSpace(tekst))
            {
                StudentiDataGrid.ItemsSource = Studenti;
                return;
            }

            // Split po zarezu i/ili razmaku
            string[] delovi = tekst
                .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .ToArray();

            IEnumerable<StudentDTO> rezultat;

            if (delovi.Length == 1)
            {
                string prezime = delovi[0];
                rezultat = Studenti.Where(s =>
                    s.Prezime != null && s.Prezime.ToLower().Contains(prezime));
            }
            else if (delovi.Length == 2)
            {
                string prezime = delovi[0];
                string ime = delovi[1];
                rezultat = Studenti.Where(s =>
                    s.Prezime != null && s.Prezime.ToLower().Contains(prezime) &&
                    s.Ime != null && s.Ime.ToLower().Contains(ime));
            }
            else if (delovi.Length == 3)
            {
                string indeks = delovi[0];
                string ime = delovi[1];
                string prezime = delovi[2];
                rezultat = Studenti.Where(s =>
                    s.printIndex != null && s.printIndex.ToLower().Contains(indeks) &&
                    s.Ime != null && s.Ime.ToLower().Contains(ime) &&
                    s.Prezime != null && s.Prezime.ToLower().Contains(prezime));
            }
            else
            {
                MessageBox.Show("Upit može da sadrži najviše tri reči!");
                StudentiDataGrid.ItemsSource = Studenti;
                return;
            }

            StudentiDataGrid.ItemsSource = new ObservableCollection<StudentDTO>(rezultat);
        }
        */
        
        public void PretraziDugmeProfesor()
        {
            string searchText = Pretraži.Text.Trim();


           
            string[] searchWords = searchText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToLower()).Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();

            if (searchWords.Length == 1)
            { 
                try
                {
                    var result = Profesori.Where(profesor => profesor.Prezime.Contains(searchWords[0])).ToList();

                 
                    ProfesoriDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
             
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (searchWords.Length == 2)
            {
                /*
                try
                {
                    var result = Profesori.Where(profesor => profesor.Prezime.Contains(searchWords[0]) && profesor.Ime.Contains(searchWords[1])).ToList();

                    ProfesoriDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                */
                
                string rec1 = searchWords[0];
                string rec2 = searchWords[1];

                var rezultat = Profesori.Where(p =>
                    (
                        (!string.IsNullOrEmpty(p.Prezime) && p.Prezime.ToLower().Contains(rec1)) &&
                        (!string.IsNullOrEmpty(p.Ime) && p.Ime.ToLower().Contains(rec2))
                    )
 
                ).ToList();

                ProfesoriDataGrid.ItemsSource = rezultat;
                
            }

            else
            {
                MessageBox.Show($"Greška prilikom pretrage: ", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }
        
        /*
        private void PretraziDugmeProfesor()
        {
            string tekst = Pretraži.Text.Trim();

            if (string.IsNullOrWhiteSpace(tekst))
            {
                ProfesoriDataGrid.ItemsSource = Profesori;
                return;
            }

            // Split po zarezu i/ili razmaku
            string[] delovi = tekst
                .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .ToArray();

            IEnumerable<ProfesorDTO> rezultat;

            if (delovi.Length == 1)
            {
                string trazeniDeo = delovi[0];
                rezultat = Profesori.Where(p =>
                    (p.Prezime != null && p.Prezime.ToLower().Contains(trazeniDeo)) ||
                    (p.Ime != null && p.Ime.ToLower().Contains(trazeniDeo)));
            }
            else if (delovi.Length == 2)
            {
                string deo1 = delovi[0];
                string deo2 = delovi[1];

                // Tražimo da oba dela postoje, bilo koji u imenu ili prezimenu, ali oba moraju biti negde
                rezultat = Profesori.Where(p =>
                    ((p.Prezime != null && p.Prezime.ToLower().Contains(deo1)) ||
                     (p.Ime != null && p.Ime.ToLower().Contains(deo1))) &&
                    ((p.Prezime != null && p.Prezime.ToLower().Contains(deo2)) ||
                     (p.Ime != null && p.Ime.ToLower().Contains(deo2)))
                );
            }
            else
            {
                MessageBox.Show("Upit može da sadrži najviše dve reči!");
                ProfesoriDataGrid.ItemsSource = Profesori;
                return;
            }

            ProfesoriDataGrid.ItemsSource = new ObservableCollection<ProfesorDTO>(rezultat);
        }
        */

        public void PretraziDugmePredmet() 
        {
            string searchText = Pretraži.Text.Trim();

            string[] searchWords = searchText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToLower()).Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();


            if (searchWords.Length == 1)
            {
               
                try
                {
                    
                    var result = Predmeti.Where(predmet => predmet.Naziv.Contains(searchWords[0])).ToList();

                    PredmetiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (searchWords.Length == 2)
            {
                /*
                try
                {
                    var result = Predmeti.Where(predmet => predmet.Sifra.ToString().Contains(searchWords[0]) && predmet.Naziv.Contains(searchWords[1])).ToList();

                    PredmetiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }*/

                string rec1 = searchWords[0];
                string rec2 = searchWords[1];

                var rezultat = Predmeti.Where(p =>
                    (
                        (!string.IsNullOrEmpty(p.Sifra) && p.Sifra.ToLower().Contains(rec1)) &&
                        (!string.IsNullOrEmpty(p.Naziv) && p.Naziv.ToLower().Contains(rec2))
                    )

                ).ToList();

                PredmetiDataGrid.ItemsSource = rezultat;
            }

            else
            {
                MessageBox.Show($"Greška prilikom pretrage: ", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        private void Datoteke_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl.SelectedIndex == 0)
            {
                if (SelectedProfesor != null)
                {
                    ProfesorStudenti profStud = new ProfesorStudenti(SelectedProfesor,PredmetController,StudentPredmetController,StudentController);
                    profStud.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Izaberite profesora za kojeg zelite da prikazete podatke");
                }
            } else
                            if (TabControl.SelectedIndex == 1)
            {
                if (SelectedPredmet != null)
                {
                    StudentUslovPredmet studentpredmet = new StudentUslovPredmet(SelectedPredmet);
                    studentpredmet.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Izaberite predmet za kojeg zelite da prikazete podatke");
                }
            }


        }
    }
}
