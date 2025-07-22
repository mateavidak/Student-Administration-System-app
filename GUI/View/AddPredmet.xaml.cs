using CLI.Controller;
using CLI.Model;
using GUI.DTO;
using GUI.Localization;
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
   
    public partial class AddPredmet : Window
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public PredmetDTO Predmet { get; set; }
        private PredmetController predmetController;
        public static IEnumerable<Semestar> Semestri => Enum.GetValues(typeof(Semestar)).Cast<Semestar>();

        public AddPredmet(PredmetController predmetController)
        {
           InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;
            Predmet = new PredmetDTO();
            this.predmetController = predmetController;

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

            if (Predmet.IsValid)
            {

                Predmet.Profesor =new Profesor() { ProfId = -1 };
                predmetController.Add(Predmet.ToPredmet());
                Close();
            }
            else
            {
                if (TranslationSource.Instance.CurrentCulture?.TwoLetterISOLanguageName == "sr")
                {
                    MessageBox.Show("Predmet ne može biti kreiran. Nisu sva polja validna.");
                }
                else
                {
                    MessageBox.Show("Subject can not be created. Not all fields are valid.");
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
