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
    public partial class MainWindow : Window, IObserver, INotifyPropertyChanged
    {
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }
        public ObservableCollection<StudentDTO> Studenti { get; set; }
        public ObservableCollection<PredmetDTO> Predmeti { get; set; }

        public ObservableCollection<KatedraDTO> Katedre { get; set; }

        public ObservableCollection<OceneNaIspituDTO> OceneNaIspitu{ get; set; }

        //novo

        private List<StudentDTO> FilteredStudenti;
        private List<ProfesorDTO> FilteredProfesori;
        private List<PredmetDTO> FilteredPredmeti;

        //

        //studenti sortiranje
        public ObservableCollection<StudentDTO> PagedStudenti { get; set; } = new ObservableCollection<StudentDTO>();
     
        private int trenutnaStranica = 1;
        private int brojPoStrani = 16;
        private string trenutnoSortiranoPo = "Prezime";
        private ListSortDirection trenutniSmerSortiranja = ListSortDirection.Ascending;

        public string TrenutnaStranaText => $"Strana {trenutnaStranica}";

        //profesori sortiranje
        public ObservableCollection<ProfesorDTO> PagedProfesori { get; set; } = new ObservableCollection<ProfesorDTO>();

        private int trenutnaStranicaProfesori = 1;
        private int brojPoStraniProfesori = 16;
        private string trenutnoSortiranoPoProfesori = "Prezime";
        private ListSortDirection trenutniSmerSortiranjaProfesori = ListSortDirection.Ascending;

        public string TrenutnaStranaProfesoriText => $"Strana {trenutnaStranicaProfesori}";


        //predmeti sortiranje
        public ObservableCollection<PredmetDTO> PagedPredmeti { get; set; } = new ObservableCollection<PredmetDTO>();

        private int trenutnaStranicaPredmeti = 1;
        private int brojPoStraniPredmeti = 16;
        private string trenutnoSortiranoPoPredmeti = "Naziv";
        private ListSortDirection trenutniSmerSortiranjaPredmeti = ListSortDirection.Ascending;

        public string TrenutnaStranaPredmetiText => $"Strana {trenutnaStranicaPredmeti}";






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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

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

            //novo

            FilteredStudenti = Studenti.ToList();
            FilteredProfesori = Profesori.ToList();
            FilteredPredmeti = Predmeti.ToList();

            //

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

        /* staro 
         * public void Update()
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

        /* staro nastavak Studenti.Clear();
         foreach (Student student in StudentController.GetAllStudent())
         {
             Indeks indeks = IndeksController.getIndexById(student.Indeks.IndeksId);
             Adresa adresa = AdresaController.getAddressById(student.Adresa.AdresaId);

             Studenti.Add(new StudentDTO(student, indeks, adresa));
         }

         trenutnaStranica = 1;
         PrimeniSortiranjeIPaginaciju();

         trenutnaStranicaProfesori = 1;
         PrimeniSortiranjeIPaginacijuProfesori();

         trenutnaStranicaPredmeti = 1;
         PrimeniSortiranjeIPaginacijuPredmeti();


     } */

        //novo
        public void Update()
        {
            Profesori.Clear();
            foreach (Profesor profesor in ProfesorController.GetAllProfesori())
            {
                Adresa adresa = AdresaController.getAddressById(profesor.Adresa.AdresaId);
                Profesori.Add(new ProfesorDTO(profesor, adresa));
            }

            Predmeti.Clear();
            foreach (Predmet predmet in PredmetController.DobaviSvePredmete())
                Predmeti.Add(new PredmetDTO(predmet));

            // OceneNaIspitu.Clear(); 
            // var sveOcene = OceneNaIspituController.GetAllOcjenaNaIspitu();
            // foreach (var ocena in sveOcene)
            //     OceneNaIspitu.Add(new OceneNaIspituDTO(ocena));

            Studenti.Clear();
            foreach (Student student in StudentController.GetAllStudent())
            {
                Indeks indeks = IndeksController.getIndexById(student.Indeks.IndeksId);
                Adresa adresa = AdresaController.getAddressById(student.Adresa.AdresaId);
                Studenti.Add(new StudentDTO(student, indeks, adresa));
            }

           
            FilteredStudenti = Studenti.ToList();
            FilteredProfesori = Profesori.ToList();
            FilteredPredmeti = Predmeti.ToList();

            
            trenutnaStranica = 1;
            PrimeniSortiranjeIPaginaciju();

            trenutnaStranicaProfesori = 1;
            PrimeniSortiranjeIPaginacijuProfesori();

            trenutnaStranicaPredmeti = 1;
            PrimeniSortiranjeIPaginacijuPredmeti();
        }

        //

        private void PrimeniSortiranjeIPaginaciju()
        {
            //staro IEnumerable<StudentDTO> sortirano = Studenti;

            //novo

            IEnumerable<StudentDTO> sortirano = FilteredStudenti;

            //

            switch (trenutnoSortiranoPo)
            {
                case "printIndex":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.printIndex)
                        : sortirano.OrderByDescending(s => s.printIndex);
                    break;
                case "Ime":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.Ime)
                        : sortirano.OrderByDescending(s => s.Ime);
                    break;
                case "Prezime":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.Prezime)
                        : sortirano.OrderByDescending(s => s.Prezime);
                    break;
                case "TrenutnaGodinaStudija":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.TrenutnaGodinaStudija)
                        : sortirano.OrderByDescending(s => s.TrenutnaGodinaStudija);
                    break;
                case "Status":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.Status)
                        : sortirano.OrderByDescending(s => s.Status);
                    break;
                case "ProsjecnaOcjena":
                    sortirano = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(s => s.ProsjecnaOcjena)
                        : sortirano.OrderByDescending(s => s.ProsjecnaOcjena);
                    break;
            }

            var stranica = sortirano.Skip((trenutnaStranica - 1) * brojPoStrani).Take(brojPoStrani).ToList();

            PagedStudenti.Clear();
            foreach (var student in stranica)
                PagedStudenti.Add(student);

            OnPropertyChanged(nameof(TrenutnaStranaText));
        }



        private void PrimeniSortiranjeIPaginacijuProfesori()
        {
            //staro  IEnumerable<ProfesorDTO> sortirano = Profesori;

            //novo

            IEnumerable<ProfesorDTO> sortirano = FilteredProfesori;
            
            //

            switch (trenutnoSortiranoPoProfesori)
            {
                case "Ime":
                    sortirano = (trenutniSmerSortiranjaProfesori == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Ime)
                        : sortirano.OrderByDescending(p => p.Ime);
                    break;
                case "Prezime":
                    sortirano = (trenutniSmerSortiranjaProfesori == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Prezime)
                        : sortirano.OrderByDescending(p => p.Prezime);
                    break;
                case "Zvanje":
                    sortirano = (trenutniSmerSortiranjaProfesori == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Zvanje)
                        : sortirano.OrderByDescending(p => p.Zvanje);
                    break;
                case "Email":
                    sortirano = (trenutniSmerSortiranjaProfesori == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Email)
                        : sortirano.OrderByDescending(p => p.Email);
                    break;
            }

            int skip = (trenutnaStranicaProfesori - 1) * brojPoStraniProfesori;
            var paginacija = sortirano.Skip(skip).Take(brojPoStraniProfesori).ToList();

            PagedProfesori.Clear();
            foreach (var profesor in paginacija)
                PagedProfesori.Add(profesor);

            OnPropertyChanged(nameof(TrenutnaStranaProfesoriText));
        }


        private void PrimeniSortiranjeIPaginacijuPredmeti()
        {
            //staro IEnumerable<PredmetDTO> sortirano = Predmeti;

            //novo

            IEnumerable<PredmetDTO> sortirano = FilteredPredmeti;

            //
            switch (trenutnoSortiranoPoPredmeti)
            {
                case "Sifra":
                    sortirano = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Sifra)
                        : sortirano.OrderByDescending(p => p.Sifra);
                    break;
                case "Naziv":
                    sortirano = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Naziv)
                        : sortirano.OrderByDescending(p => p.Naziv);
                    break;
                case "Semestar":
                    sortirano = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Semestar)
                        : sortirano.OrderByDescending(p => p.Semestar);
                    break;
                case "GodIzvodjenja":
                    sortirano = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.GodIzvodjenja)
                        : sortirano.OrderByDescending(p => p.GodIzvodjenja);
                    break;
                case "Espb":
                    sortirano = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                        ? sortirano.OrderBy(p => p.Espb)
                        : sortirano.OrderByDescending(p => p.Espb);
                    break;
            }

            int skip = (trenutnaStranicaPredmeti - 1) * brojPoStraniPredmeti;
            var paginacija = sortirano.Skip(skip).Take(brojPoStraniPredmeti).ToList();

            PagedPredmeti.Clear();
            foreach (var predmet in paginacija)
                PagedPredmeti.Add(predmet);

            OnPropertyChanged(nameof(TrenutnaStranaPredmetiText));
        }


        private void StudentiDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string novoPolje = e.Column.SortMemberPath;

            if (trenutnoSortiranoPo == novoPolje)
            {
                trenutniSmerSortiranja = (trenutniSmerSortiranja == ListSortDirection.Ascending)
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                trenutnoSortiranoPo = novoPolje;
                trenutniSmerSortiranja = ListSortDirection.Ascending;
            }

            foreach (var col in StudentiDataGrid.Columns)
                col.SortDirection = null;

            e.Column.SortDirection = trenutniSmerSortiranja;
            trenutnaStranica = 1;
            PrimeniSortiranjeIPaginaciju();
        }




        private void ProfesoriDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string novoPolje = e.Column.SortMemberPath;

            if (trenutnoSortiranoPoProfesori == novoPolje)
            {
                trenutniSmerSortiranjaProfesori = (trenutniSmerSortiranjaProfesori == ListSortDirection.Ascending)
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                trenutnoSortiranoPoProfesori = novoPolje;
                trenutniSmerSortiranjaProfesori = ListSortDirection.Ascending;
            }

            e.Column.SortDirection = trenutniSmerSortiranjaProfesori;
            trenutnaStranicaProfesori = 1;
            PrimeniSortiranjeIPaginacijuProfesori();
        }

        private void PredmetiDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string novoPolje = e.Column.SortMemberPath;

            if (trenutnoSortiranoPoPredmeti == novoPolje)
            {
                trenutniSmerSortiranjaPredmeti = (trenutniSmerSortiranjaPredmeti == ListSortDirection.Ascending)
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                trenutnoSortiranoPoPredmeti = novoPolje;
                trenutniSmerSortiranjaPredmeti = ListSortDirection.Ascending;
            }

            e.Column.SortDirection = trenutniSmerSortiranjaPredmeti;
            trenutnaStranicaPredmeti = 1;
            PrimeniSortiranjeIPaginacijuPredmeti();
        }



        private void SledecaStrana_Click(object sender, RoutedEventArgs e)
        {
            //staro int maxStrana = (int)Math.Ceiling((double)Studenti.Count / brojPoStrani);

            //novo

            int maxStrana = (int)Math.Ceiling((double)FilteredStudenti.Count / brojPoStrani);

            //

            if (trenutnaStranica < maxStrana)
            {
                trenutnaStranica++;
                PrimeniSortiranjeIPaginaciju();
            }
        }

        private void PrethodnaStrana_Click(object sender, RoutedEventArgs e)
        {
            if (trenutnaStranica > 1)
            {
                trenutnaStranica--;
                PrimeniSortiranjeIPaginaciju();
            }
        }


        private void SledecaStranaProfesori_Click(object sender, RoutedEventArgs e)
        {
            int maxStrana = (int)Math.Ceiling((double)Profesori.Count / brojPoStraniProfesori);
            if (trenutnaStranicaProfesori < maxStrana)
            {
                trenutnaStranicaProfesori++;
                PrimeniSortiranjeIPaginacijuProfesori();
            }
        }

        private void PrethodnaStranaProfesori_Click(object sender, RoutedEventArgs e)
        {
            if (trenutnaStranicaProfesori > 1)
            {
                trenutnaStranicaProfesori--;
                PrimeniSortiranjeIPaginacijuProfesori();
            }
        }


        private void SledecaStranaPredmeti_Click(object sender, RoutedEventArgs e)
        {
            int maxStrana = (int)Math.Ceiling((double)Predmeti.Count / brojPoStraniPredmeti);
            if (trenutnaStranicaPredmeti < maxStrana)
            {
                trenutnaStranicaPredmeti++;
                PrimeniSortiranjeIPaginacijuPredmeti();
            }
        }

        private void PrethodnaStranaPredmeti_Click(object sender, RoutedEventArgs e)
        {
            if (trenutnaStranicaPredmeti > 1)
            {
                trenutnaStranicaPredmeti--;
                PrimeniSortiranjeIPaginacijuPredmeti();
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

            //staro StudentiDataGrid.ItemsSource = new ObservableCollection<StudentDTO>(rezultat);

            //novo

            FilteredStudenti = rezultat.ToList();
            trenutnaStranica = 1;
            PrimeniSortiranjeIPaginaciju();

            //

        }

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

            //staro ProfesoriDataGrid.ItemsSource = new ObservableCollection<ProfesorDTO>(rezultat);

            //novo

            FilteredProfesori = rezultat.ToList();
            trenutnaStranica = 1;
            PrimeniSortiranjeIPaginacijuProfesori();


        }


        /* staro  public void PretraziDugmePredmet()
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

        /* nastavak starog string rec1 = searchWords[0];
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
 } */

        //novo

        public void PretraziDugmePredmet()
        {
            string searchText = Pretraži.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                FilteredPredmeti = Predmeti.ToList();
                trenutnaStranicaPredmeti = 1;
                PrimeniSortiranjeIPaginacijuPredmeti();
                return;
            }

            string[] searchWords = searchText
                .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .ToArray();

            IEnumerable<PredmetDTO> rezultat;

            if (searchWords.Length == 1)
            {
                string rec = searchWords[0];

                rezultat = Predmeti.Where(p =>
                    (!string.IsNullOrEmpty(p.Sifra) && p.Sifra.ToLower().Contains(rec)) ||
                    (!string.IsNullOrEmpty(p.Naziv) && p.Naziv.ToLower().Contains(rec)));
            }
            else if (searchWords.Length == 2)
            {
                string rec1 = searchWords[0];
                string rec2 = searchWords[1];

                rezultat = Predmeti.Where(p =>
                    (!string.IsNullOrEmpty(p.Sifra) && p.Sifra.ToLower().Contains(rec1)) &&
                    (!string.IsNullOrEmpty(p.Naziv) && p.Naziv.ToLower().Contains(rec2)));
            }
            else
            {
                MessageBox.Show("Upit može da sadrži najviše dve reči!", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                FilteredPredmeti = Predmeti.ToList();
                trenutnaStranicaPredmeti = 1;
                PrimeniSortiranjeIPaginacijuPredmeti();
                return;
            }

            FilteredPredmeti = rezultat.ToList();
            trenutnaStranicaPredmeti = 1;
            PrimeniSortiranjeIPaginacijuPredmeti();
        }

        //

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
