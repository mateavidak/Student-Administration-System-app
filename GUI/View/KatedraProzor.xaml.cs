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
    /// <summary>
    /// Interaction logic for KatedraProzor.xaml
    /// </summary>
    public partial class KatedraProzor : Window
    {

        private KatedraController KatedraController { get; set; }   
        public ObservableCollection<KatedraDTO> Katedre { get; set; }
        public KatedraDTO Katedra;
        public KatedraProzor(KatedraController KatedraController)
        {
            InitializeComponent();
            DataContext = this;
            Katedra = new KatedraDTO();
            this.KatedraController = KatedraController;
        }
    }
}
