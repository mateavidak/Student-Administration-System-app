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
using CLI.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using GUI.Localization;

namespace GUI.View
{

    public partial class UpdateStudent : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public MainWindow SelectedStudent { get; set; }
        public string prezime;
        public string ime;
        public DateOnly datumRodjenja;
        public string kontaktTelefon;
        public int adresaId;
        public string ulica;
        public string broj;
        public string grad;
        public string drzava;
        public Adresa adresa;
        public int indeksId;
        public string oznakaSmjera;
        public int brojUpisa;
        public int godinaUpisa;
        public int Espb;
        public DateTime dateTime { get; set; }
        public string Email;
        public Indeks indeks;

        public double prosjecnaOcjena;

        public int Id;
        public Status statusStudenta { get; set; }


        private Student studentObjekat = new Student();

        public event PropertyChangedEventHandler? PropertyChanged;

        public StudentDTO Student { get; set; }

        private StudentController studentController;

        private AdresaController adresaController;

        private IndeksController indeksController;
        private PredmetController predmetController;
        private StudentPredmetController studentpredmetController;

        public List<Status> Statusi { get; set; } = Enum.GetValues(typeof(Status)).Cast<Status>().ToList();


        public ObservableCollection<OceneNaIspituDTO> Polozeno { get; set; }
        public ObservableCollection<PredmetDTO> NepolozeniPredmeti { get; set; }
        private OceneNaIspituController ocenaController;

        private StudentDTO student;





        public UpdateStudent(StudentController studentController, StudentDTO selectedStudent, AdresaController adresaController, IndeksController indeksController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
            Student = new StudentDTO();
            Student = selectedStudent;

            ime = this.Student.Ime;
            prezime = this.Student.Prezime;
            Email = this.Student.EmailAdresa;
            Id = this.Student.Id;
            this.datumRodjenja = new DateOnly(datumRodjenja.Year, datumRodjenja.Month, datumRodjenja.Day);
            kontaktTelefon = this.Student.KontaktTelefon;

            Statusi = new List<Status>();
            Statusi.Add(Status.B);
            Statusi.Add(Status.S);

            statusStudenta = this.Student.Status;

            indeksId = this.Student.IndeksId;
            oznakaSmjera = this.Student.OznakaSmjera;
            brojUpisa = this.Student.BrojUpisa;
            godinaUpisa = this.Student.GodinaUpisa;
            Indeks indeks = new Indeks(indeksId, oznakaSmjera, brojUpisa, godinaUpisa);

            adresaId = this.Student.AdresaId;
            ulica = this.Student.Ulica;
            broj = this.Student.Broj;
            grad = this.Student.Grad;
            drzava = this.Student.Drzava;
            Adresa adresa = new Adresa(adresaId, ulica, broj, grad, drzava);

            prosjecnaOcjena = this.Student.ProsjecnaOcjena;

            this.studentController = studentController;
            this.adresaController = adresaController;
            this.indeksController = indeksController;
            this.ocenaController = new OceneNaIspituController();
            this.predmetController = new PredmetController();
            this.studentpredmetController = new StudentPredmetController();


            //Student = selectedStudent;

            UcitajPolozeneIspite();
            UcitajNepolozenePredmete();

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
            if (Student.IsValid)
            {
                adresaController.Update(Student.ToAdresa());
                indeksController.Update(Student.ToIndeks());
                studentController.Update(Student.ToStudent());



                Close();
            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Student ne može biti ažuriran. Nisu svi podaci validni.");
                }
                else
                {
                    MessageBox.Show("Student can not be updated. Not all fields are valid.");
                }

            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            studentController.Update(Student.ToStudent());
            Close();
        }

        private void UcitajPolozeneIspite()
        {
            var ocenaController = new OceneNaIspituController();

            Student.SpisakPolozenihIspita = ocenaController
                .GetAllOcjenaNaIspitu()
                .Where(o => o.StudentKojiJePolozioIspit == Student.Id && (int)o.Ocjene >= 6)
                .Select(o => new OceneNaIspituDTO(o))
                .ToList();

            var predmetController = new PredmetController();

            var sveOcene = ocenaController.GetAllOcjenaNaIspitu();
            var sviPredmeti = predmetController.DobaviSvePredmete();



            var polozeneDTO = sveOcene
                .Where(o => o.StudentKojiJePolozioIspit == Student.Id && (int)o.Ocjene >= 6)
                .Select(o => new OceneNaIspituDTO(o))
                .ToList();

            var polozeneZaPrikaz = polozeneDTO
                .Select(ocena =>
                {
                    var predmet = sviPredmeti.FirstOrDefault(p => p.PredmetId == ocena.PredmetId);
                    if (predmet == null) return null;

                    return new
                    {
                        Sifra = predmet.Sifra,
                        Naziv = predmet.Naziv,
                        BrojEspb = predmet.Espb,
                        PredmetId = ocena.PredmetId,
                        Ocjene = (int)ocena.Ocjene,
                        DatumPolaganja = ocena.DatumPolaganjaIspita
                    };
                })
                .Where(x => x != null)
                .ToList();

            PolozeniDataGrid.ItemsSource = polozeneZaPrikaz;

            int ukupnoEspb = polozeneZaPrikaz.Sum(ocena =>
            {
                var predmetController = new PredmetController();
                var sviPredmeti = predmetController.DobaviSvePredmete();
                var predmet = sviPredmeti.FirstOrDefault(p => p.PredmetId == ocena.PredmetId);
                return predmet != null ? predmet.Espb : 0;
            });

            if (polozeneZaPrikaz.Count > 0)
            {
                if (Student.SpisakPolozenihIspita != null && Student.SpisakPolozenihIspita.Count > 0)
                {
                    double prosek = Student.SpisakPolozenihIspita
                        .Average(o => (int)o.Ocjene);
                    Student.ProsjecnaOcjena = prosek;
                    prosjecnaOcjena = prosek;
        

                    ProsjekTextBlock.Text = prosek.ToString("0.00");
                }
                else
                {
                    prosjecnaOcjena = 5.0;
                    ProsjekTextBlock.Text = "0";
                    Student.ProsjecnaOcjena = 5;

                }

                EspbTextBlock.Text = ukupnoEspb.ToString();
            }
            else
            {
                ProsjekTextBlock.Text = "0";
                EspbTextBlock.Text = "0";
                Student.prosjecnaOcjena = 5;
            }
        }

        private void PonistiOcjenu_Click(object sender, RoutedEventArgs e)
        {
            var selektovanaOcena = PolozeniDataGrid.SelectedItem;
            if (selektovanaOcena == null)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Izaberi ocenu za poništavanje");
                }
                else
                {
                    MessageBox.Show("Please select a grade to revoke");
                }
                return;
            }

            int predmetId = (int)selektovanaOcena.GetType().GetProperty("PredmetId").GetValue(selektovanaOcena);
            string nazivPredmeta = (string)selektovanaOcena.GetType().GetProperty("Naziv").GetValue(selektovanaOcena);
            string naslov;
            string poruka;

            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
            {
                naslov = "Potvrda";
                poruka = $"Da li ste sigurni da želite da poništite ocenu iz predmeta '{nazivPredmeta}'?";
            }
            else
            {
                naslov = "Confirmation";
                poruka = $"Are you sure you want to revoke the grade for the subject '{nazivPredmeta}'?";
            }

            var rezultat = MessageBox.Show(poruka, naslov, MessageBoxButton.YesNo);

            if (rezultat != MessageBoxResult.Yes)
                return;

            var ocenaController = new OceneNaIspituController();
            var sveOcene = ocenaController.GetAllOcjenaNaIspitu();

            var ocenaZaBrisanje = sveOcene.FirstOrDefault(o => o.StudentKojiJePolozioIspit == Student.Id && o.PredmetId == predmetId);
            if (ocenaZaBrisanje != null)
            {
                ocenaController.PonistiOcjenu(ocenaZaBrisanje);
            }

            var sviPredmeti = predmetController.DobaviSvePredmete();
            var predmet = sviPredmeti.FirstOrDefault(p => p.PredmetId == predmetId);
            if (predmet != null)
            {
                var predmetDTO = new PredmetDTO(predmet);

                if (!Student.SpisakNepolozenihIspita.Any(p => p.PredmetId == predmetId))
                {
                    Student.SpisakNepolozenihIspita.Add(predmetDTO);

                    studentpredmetController.Add(new StudentPredmet
                    {
                        IdStudenta = Student.Id,
                        IdPredmeta = predmetId
                    });
                }
            }

            string poruka1;

            if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
            {
                poruka1 = "Ocena je uspešno poništena.";
            }
            else
            {
                poruka1 = "Grade has been successfully revoked.";
            }

            MessageBox.Show(poruka1);

            UcitajPolozeneIspite();
            UcitajNepolozenePredmete();
        }

        private void UcitajNepolozenePredmete()
        {

            var sviPredmeti = predmetController.DobaviSvePredmete();
            var sviStudentPredmeti = studentpredmetController.DobaviPredmetepoStudentu(Student.Id);

            var polozeniPredmetiIds = Student.SpisakPolozenihIspita.Select(p => p.PredmetId).ToHashSet();
            var nepolozeniIds = sviStudentPredmeti.Select(sp => sp.IdPredmeta).ToHashSet();

            var nepolozeni = sviPredmeti
                .Where(p => !polozeniPredmetiIds.Contains(p.PredmetId) && nepolozeniIds.Contains(p.PredmetId))
                .Select(p => new PredmetDTO(p));

            NepolozeniPredmeti = new ObservableCollection<PredmetDTO>(nepolozeni);
            DataGridNepolozeni.ItemsSource = NepolozeniPredmeti;
        }

        private void DodajNepolozeniPredmet_Click(object sender, RoutedEventArgs e)
        {

            var dijalog = new DodavanjePredmetaStudentu(Student, studentController, predmetController,studentpredmetController);

            dijalog.ShowDialog();

            UcitajNepolozenePredmete();
        }

        private void UkloniNepolozeniPredmet_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridNepolozeni.SelectedItem is PredmetDTO selected)
            {

                string pitanje, naslov;

                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    pitanje = "Da li ste sigurni da želite da uklonite predmet?";
                    naslov = "Uklanjanje predmeta";
                }
                else
                {
                    pitanje = "Are you sure you want to remove the subject?";
                    naslov = "Remove Subject";
                }

                var rezultat = MessageBox.Show(pitanje, naslov, MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (rezultat == MessageBoxResult.Yes)
                {
                    var zapis = studentpredmetController
                    .DobaviPredmetepoStudentu(Student.Id)
                    .FirstOrDefault(sp => sp.IdPredmeta == selected.PredmetId);

                    if (zapis != null)
                    {
                        studentpredmetController.Delete(zapis.Id);
                    }

                    NepolozeniPredmeti.Remove(selected);
                }
            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Izaberite predmet za brisanje.");
                }
                else
                {
                    MessageBox.Show("Please select a subject to delete.");
                }
            }
        }

        private void PolaganjeNepolozenogPredmeta_Click(object sender, RoutedEventArgs e)
        {


            var selektovaniPredmet = DataGridNepolozeni.SelectedItem as PredmetDTO;
            if (selektovaniPredmet == null)
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Izaberite predmet iz tabele nepoloženih.");
                }
                else
                {
                    MessageBox.Show("Please select a subject from the list of failed subjects.");
                }
                return;
            }

            var upisOcene = new UpisOcene(selektovaniPredmet, Student.Id);
            upisOcene.Owner = this;

            if (upisOcene.ShowDialog() == true)
            {
                var novaOcena = upisOcene.NovaOcena;

                var ocenaController = new OceneNaIspituController();
                if (upisOcene.NovaOcena != null)
                {
                    ocenaController.Add(upisOcene.NovaOcena.ToOcenaNaIspitu());
                }
                Student.SpisakPolozenihIspita.Add(novaOcena);

                var studentPredmetController = new StudentPredmetController();
                var sviZapisi = studentpredmetController.DobaviSveStudentPredmete(); 
                var zapis = sviZapisi.FirstOrDefault(sp => sp.IdStudenta == Student.Id && sp.IdPredmeta == selektovaniPredmet.PredmetId);

                studentPredmetController.Delete(zapis.Id);

                NepolozeniPredmeti.Remove(selektovaniPredmet);

                UcitajPolozeneIspite(); 

            }

        }
    }
}
