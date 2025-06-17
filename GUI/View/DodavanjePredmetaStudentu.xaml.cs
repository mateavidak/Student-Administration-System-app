using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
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
using CLI.Controller;
using CLI.Model;
using GUI.DTO;
using CLI.Observer;
using CLI.DAO;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for DodavanjePredmetaStudentu.xaml
    /// </summary>
    public partial class DodavanjePredmetaStudentu : Window
    {
        public ObservableCollection<PredmetDTO> PredmetiZaDodavanje { get; set; } = new();
        public ObservableCollection<PredmetDTO> SviPredmeti { get; set; }
        public StudentDTO Student { get; set; }

        private readonly StudentController studentController;
        private readonly PredmetController predmetController;
        public DodavanjePredmetaStudentu(StudentDTO student, StudentController studentController, PredmetController predmetController)
        {
            InitializeComponent();
            DataContext = this;

            this.Student = student;
            this.studentController = studentController;
            this.predmetController = predmetController;

            SviPredmeti = new ObservableCollection<PredmetDTO>(
                predmetController.DobaviSvePredmete().Select(p => new PredmetDTO(p)));

            UcitajPredmete();

        }

        private void UcitajPredmete()
        {
            PredmetiZaDodavanje.Clear();
            foreach (var predmet in SviPredmeti)
            {
                bool vecIma = Student.SpisakNepolozenihIspita.Any(p => p.PredmetId == predmet.PredmetId) ||
                              Student.SpisakPolozenihIspita.Any(p => p.PredmetId == predmet.PredmetId);

                if (!vecIma )
                {
                    PredmetiZaDodavanje.Add(predmet);
                }
            }
        }
        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (PredmetiListBox.SelectedItem is PredmetDTO selektovani)
            {
                Student.SpisakNepolozenihIspita.Add(selektovani);
                studentController.Update(Student.ToStudent());
                MessageBox.Show("Predmet uspjesno dodat.");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Morate izabrati predmet.");
            }

        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
