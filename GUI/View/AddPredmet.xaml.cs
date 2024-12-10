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

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddPredmet.xaml
    /// </summary>
    public partial class AddPredmet : Window
    {
        public PredmetDTO Predmet { get; set; }
        private PredmetController predmetController;
        public List<string> Semestar { get; set; } = new List<string> { "Letnji", "Zimski" };

        public AddPredmet(PredmetController predmetController)
        {
           InitializeComponent();
            DataContext = this;
            Predmet = new PredmetDTO();
            this.predmetController = predmetController;

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                predmetController.Add(Predmet.ToPredmet());
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške: {ex.Message}\n{ex.StackTrace}");

            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
