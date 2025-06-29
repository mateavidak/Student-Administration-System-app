using CLI.Controller;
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
using System.Windows.Shapes;
using CLI.Observer;
using GUI.DTO;
using CLI.Model;

namespace GUI.View
{
    
    public partial class KatedraProzor : Window
    {

        private KatedraController KatedraController { get; set; }   
        public ObservableCollection<KatedraDTO> Katedre { get; set; }
        public KatedraDTO? SelectedKatedra { get; set; }
        private ProfesorController ProfesorController;

        public KatedraProzor(KatedraController katedraController,ProfesorController profesorController)
        {
            InitializeComponent();
            KatedraController = katedraController;
            ProfesorController = profesorController;
            Katedre = new ObservableCollection<KatedraDTO>();
            DataContext = this;


            var sveKatedre = KatedraController.GetAllKatedra();

            foreach (var k in sveKatedre)
            {
                string imePrezime = "Nepostavljen";
                if (k.SefKatedre > 0)
                {
                    var profesor = ProfesorController.GetProfesorById(k.SefKatedre);
                    if (profesor != null)
                        imePrezime = profesor.Ime + " " + profesor.Prezime;
                }

                Katedre.Add(new KatedraDTO
                {
                    KatedraId = k.KatedraId,
                    NazivKatedre = k.NazivKatedre,
                    SefKatedre = k.SefKatedre,
                    ImePrezimeSefa=imePrezime
                });
            }
        }


        private void PrikaziProfesore_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedKatedra == null)
            {
                MessageBox.Show("Molimo selektujte katedru.");
                return;
            }

            var sviProfesori = ProfesorController.GetAllProfesori(); 
            var profesoriDTO = sviProfesori
                .Where(p => p.KatedraId == SelectedKatedra.KatedraId)
                .Select(p => new ProfesorDTO(p,p.Adresa))
                .ToList();

            var prozor = new ProfesoriZaKatedre(profesoriDTO,SelectedKatedra);
            prozor.ShowDialog();
        }
    }
}
