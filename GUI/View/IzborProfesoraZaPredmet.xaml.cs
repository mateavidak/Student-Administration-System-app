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


namespace GUI.View
{
    /// <summary>
    /// Interaction logic for IzborProfesoraZaPredmet.xaml
    /// </summary>
    public partial class IzborProfesoraZaPredmet : Window
    {

        private PredmetController predmetController;
        private ProfesorController profesorController;
        private PredmetDTO predmet;

        private List<Profesor> listpredmeti = new List<Profesor>(); 
        private List<string> list = new List<string>(); 
        public IzborProfesoraZaPredmet(PredmetDTO SelectedPredmet,ProfesorController profesorController,PredmetController predmetController)
        {

            DataContext = this;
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
            InitializeComponent();
        }

        private void DodajProfesora(object sender, RoutedEventArgs e)
        {
            if (listaprofa.SelectedIndex != -1)
            {
                string pred = listaprofa.SelectedItem.ToString();
                string[] ProfesorKojiPredaje = pred.Split(" ");
                predmet.Profesor = listpredmeti.Find(prof => prof.Ime == ProfesorKojiPredaje[0] && prof.Prezime == ProfesorKojiPredaje[1]);

                predmetController.Update(predmet.ToPredmet());
                this.Close();
            }
        }


        private void Odustani(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
