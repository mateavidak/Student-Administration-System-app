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

        private IndeksController IndeksController { get; set; }

        private KatedraController KatedraController { get; set; }  
        
        private AdresaController AdresaController { get; set; }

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
            IndeksController = new IndeksController();
            AdresaController = new AdresaController();


            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            StudentController.Subscribe(this);
            ProfesorController.Subscribe(this);
            PredmetController.Subscribe(this);
            IndeksController.Subscribe(this);
            AdresaController.Subscribe(this);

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
            //var adrese = AdresaController.GetAllAdrese();
            //var profesori = ProfesorController.GetAllProfesori();


            //foreach (Adresa adresa in adrese)
            //{

            //    Profesor profesor = profesori.FirstOrDefault(p => p.Adresa.AdresaId == adresa.AdresaId);

            //    if (profesor != null)
            //    {
            //        Profesori.Add(new ProfesorDTO(profesor, adresa));
            //    }

            //}


            Predmeti.Clear();
            foreach (Predmet predmet in PredmetController.DobaviSvePredmete()) Predmeti.Add(new PredmetDTO(predmet));


            Studenti.Clear();
            foreach (Student student in StudentController.GetAllStudent())
            {
                Indeks indeks = IndeksController.getIndexById(student.Indeks.IndeksId);
                Adresa adresa = AdresaController.getAddressById(student.Adresa.AdresaId);
                Studenti.Add(new StudentDTO(student, indeks,adresa));
            }

            //Studenti.Clear();
            //foreach (Student student in StudentController.GetAllStudent())
            //{
            //    //Address studentAddress = addressController.getAddressById(student.Address.id);
            //    Indeks indeks = IndeksController.getIndexById(student.Indeks.IndeksId);
            //    Adresa adresa = AdresaController.getAddressById(student.Adresa.AdresaId);
            //    Studenti.Add(new StudentDTO(student, indeks,adresa));
            //}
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



        //open

        private void Katedre_Open(object sender, RoutedEventArgs e)
        {
            KatedraProzor katedra = new KatedraProzor(KatedraController);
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


        //update

        private void Update_Click(object sender, RoutedEventArgs e) 
        {
            if (TabControl.SelectedIndex == 0)
            {
                if (SelectedProfesor != null)
                {
                    UpdateProfesor updateProfesor = new UpdateProfesor(ProfesorController, SelectedProfesor, AdresaController);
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
                    updatePredmet.Show();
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
                    updateStudent.Show();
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

            // Pokreće se pretraga kada se pritisne dugme za pretragu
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

            // Prikazuje se automatska pretraga kada se tekst polja promeni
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
            string searchText = Pretraži.Text.Trim();

            // Podela unosa na reči
            string[] searchWords = searchText.Split(',');

            // Implementirajte logiku pretrage na osnovu broja unetih reči
            if (searchWords.Length == 1)
            {
                // Pretraga po prezimenu
                // Prikazivanje samo studenata čija prezimena sadrže unetu reč
                try
                {
                    // Primer: Pretpostavka da imate listu objekata Student sa odgovarajućim svojstvima
                    var result = Studenti.Where(student => student.Prezime.Contains(searchWords[0])).ToList();

                    // Ažurirajte DataGrid sa rezultatima pretrage
                    StudentiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    // Tretirajte greške pretrage, možete prikazati poruku korisniku ili logovati grešku
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (searchWords.Length == 2)
            {
                try
                {
                    var result = Studenti.Where(student => student.Prezime.Contains(searchWords[0]) && student.Ime.Contains(searchWords[1])).ToList();

                    StudentiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (searchWords.Length == 3)
            {/*
                try
                {
                    var result = Studenti.Where(student => student.IndeksString.Contains(searchWords[0]) && student.Prezime.Contains(searchWords[1]) && student.Ime.Contains(searchWords[2])).ToList();

                    StudentiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }*/
            }
            else
            {
                MessageBox.Show($"Greška prilikom pretrage: ", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        public void PretraziDugmeProfesor()
        {
            string searchText = Pretraži.Text.Trim();

            // Podela unosa na reči
            string[] searchWords = searchText.Split(',');

            // Implementirajte logiku pretrage na osnovu broja unetih reči
            if (searchWords.Length == 1)
            {
                // Pretraga po prezimenu
                // Prikazivanje samo studenata čija prezimena sadrže unetu reč
                try
                {
                    // Primer: Pretpostavka da imate listu objekata Student sa odgovarajućim svojstvima
                    var result = Profesori.Where(profesor => profesor.Prezime.Contains(searchWords[0])).ToList();

                    // Ažurirajte DataGrid sa rezultatima pretrage
                    ProfesoriDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    // Tretirajte greške pretrage, možete prikazati poruku korisniku ili logovati grešku
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (searchWords.Length == 2)
            {
                try
                {
                    var result = Profesori.Where(profesor => profesor.Prezime.Contains(searchWords[0]) && profesor.Ime.Contains(searchWords[1])).ToList();

                    ProfesoriDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            else
            {
                MessageBox.Show($"Greška prilikom pretrage: ", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }

        public void PretraziDugmePredmet() 
        {
            string searchText = Pretraži.Text.Trim();

            // Podela unosa na reči
            string[] searchWords = searchText.Split(',');

            // Implementirajte logiku pretrage na osnovu broja unetih reči
            if (searchWords.Length == 1)
            {
                // Pretraga po prezimenu
                // Prikazivanje samo studenata čija prezimena sadrže unetu reč
                try
                {
                    // Primer: Pretpostavka da imate listu objekata Student sa odgovarajućim svojstvima
                    var result = Predmeti.Where(predmet => predmet.Naziv.Contains(searchWords[0])).ToList();

                    // Ažurirajte DataGrid sa rezultatima pretrage
                    PredmetiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    // Tretirajte greške pretrage, možete prikazati poruku korisniku ili logovati grešku
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (searchWords.Length == 2)
            {
                try
                {
                    var result = Predmeti.Where(predmet => predmet.Sifra.ToString().Contains(searchWords[0]) && predmet.Naziv.Contains(searchWords[1])).ToList();

                    PredmetiDataGrid.ItemsSource = result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom pretrage: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            else
            {
                MessageBox.Show($"Greška prilikom pretrage: ", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        //private void UpdateProfesori()
        //{
        //    Profesori.Clear();
        //    List<Profesor>? profesori = ProfesorController.GetAllProfesori(); // Metoda koja vraća sve profesore
        //    if (profesori != null)
        //    {
        //        foreach (Profesor profesor in profesori)
        //            Profesori.Add(new ProfesorDTO(profesor, adresa));  // Dodajemo profesore u DTO listu
        //    }
        //}
        /*
        private void UpdateStudenti()
        {
            Studenti.Clear();
            List<Student>? studenti = StudentController.GetAllStudent(); // Metoda koja vraća sve studente
            List<Indeks>? indeksi = IndeksController.GetAllIndexes();
            if (studenti != null)
            {
                foreach (Student student in studenti)
                    foreach(Indeks indeks in indeksi)
                        foreach(Adresa adresa in adre)
                    Studenti.Add(new StudentDTO(student,indeks));  // Dodajemo studente u DTO listu
            }
        }*/

        //private void UpdatePredmeti()
        //{
        //    Predmeti.Clear();
        //    List<Predmet>? predmeti = PredmetController.DobaviSvePredmete(); // Metoda koja vraća sve predmete
        //    if (predmeti != null)
        //    {
        //        foreach (Predmet predmet in predmeti)
        //            Predmeti.Add(new PredmetDTO(predmet));  // Dodajemo predmete u DTO listu
        //    }
        //}





    }
}
