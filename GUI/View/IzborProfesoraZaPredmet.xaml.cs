using CLI.Controller;
using CLI.Model;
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
using GUI.DTO;
using System.Collections.ObjectModel;
using CLI.Observer;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for IzborProfesoraZaPredmet.xaml
    /// </summary>
    public partial class IzborProfesoraZaPredmet : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";

        private PredmetController predmetController;
        private ProfesorController profesorController;
        private PredmetDTO predmet;
        private AdresaController adresaController;
        public ObservableCollection<ProfesorDTO> Profesori { get; set; }


        private List<Profesor> listpredmeti = new List<Profesor>(); 
        private List<string> list = new List<string>(); 
        public IzborProfesoraZaPredmet(PredmetDTO SelectedPredmet,ProfesorController profesorController,PredmetController predmetController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
            this.predmetController = predmetController;
            this.profesorController = profesorController;

            predmet = SelectedPredmet;

            foreach (Profesor profesor in profesorController.GetAllProfesori())
            {
                listpredmeti.Add(profesor);
                string pomocni = profesor.Ime + " " + profesor.Prezime;
                list.Add(pomocni);
            }
            listaprofa.ItemsSource = list;

           // Update();
        }
        /*
        public void Update()
        {

            predmetController.Update(predmet.ToPredmet());

            foreach (Profesor profesor in profesorController.GetAllProfesori())
            {
                Adresa adresa = adresaController.getAddressById(profesor.Adresa.AdresaId);
                Profesori.Add(new ProfesorDTO(profesor, adresa));
            }




        }*/

        private void DodajProfesora(object sender, RoutedEventArgs e)
        {
            if (listaprofa.SelectedIndex != -1)
            {
                string pred = listaprofa.SelectedItem.ToString();
                string[] ProfesorKojiPredaje = pred.Split(" ");
                predmet.Profesor = listpredmeti.Find(prof => prof.Ime == ProfesorKojiPredaje[0] && prof.Prezime == ProfesorKojiPredaje[1]);
                
                predmet.Profesor.PredmetiPredaje.Add(predmet.ToPredmet());
               // predmetController.Update(predmet.ToPredmet());
                this.Close();
            }
        }


        private void Odustani(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
