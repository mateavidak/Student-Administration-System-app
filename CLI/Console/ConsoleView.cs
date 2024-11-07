using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Console
{
    public class ConsoleView
    {
        private readonly StudentDAO _studentDao;
        private readonly ProfesorDAO _profesorDao;
        private readonly PredmetDAO _predmetDao;
        private readonly KatedraDAO _katedraDao;
        private readonly AdresaDAO _adresaDao;
        private readonly IndeksDAO _indeksDao;
        private readonly OcenaNaIspituDAO _ocenaNaIspituDao;
        public ConsoleView()
        {
            _studentDao = new StudentDAO();
            _profesorDao = new ProfesorDAO();
            _predmetDao = new PredmetDAO();
            _katedraDao = new KatedraDAO();
            _adresaDao = new AdresaDAO();
            _indeksDao = new IndeksDAO();
            _ocenaNaIspituDao = new OcenaNaIspituDAO();
        }

        public void RunMenu()
        {
            while (true)
            {
                ShowMenu();
                string userInput = System.Console.ReadLine() ?? "0";
                if (userInput == "0") break;
                HandleMenuInput(userInput);
            }
        }

        private void ShowMenu()
        {
            System.Console.WriteLine("\nIzaberite opciju: ");
            System.Console.WriteLine("1: Studenti");
            System.Console.WriteLine("2: Profesori");
            System.Console.WriteLine("3: Predmeti");
            System.Console.WriteLine("4: Indeksi");
            System.Console.WriteLine("5: Katedre");
            System.Console.WriteLine("6: Ocjene");
            System.Console.WriteLine("7: Adrese");
            System.Console.WriteLine("0: Zatvori");
        }
        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    StudentConsoleView studView = new StudentConsoleView(_studentDao);
                    studView.RunMenu();
                    break;
               case "2":
                    ProfesorConsoleView profView = new ProfesorConsoleView(_profesorDao);
                    profView.RunMenu();
                    break;
                case "3":
                    PredmetConsolleView predView = new PredmetConsolleView(_predmetDao);
                    predView.RunMenu();
                    break;
                case "4":
                    IndeksConsolleView indeksView = new IndeksConsolleView(_indeksDao);
                    indeksView.RunMenu();
                    break;
                case "5":
                    KatedraConsoleView katedraView = new KatedraConsoleView(_katedraDao);
                    katedraView.RunMenu();
                    break;
                case "6":
                    OcenaConsolleView oceneView = new OcenaConsolleView(_ocenaNaIspituDao);
                    oceneView.RunMenu();
                    break;
                case "7":
                    AdresaConsolleView adresaView = new AdresaConsolleView(_adresaDao);
                    adresaView.RunMenu();
                    break;



            }
        }
       
    }
}
