using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Console
{
    public class KatedraConsoleView
    {
        private readonly KatedraDAO _katedraDao;

        public KatedraConsoleView(KatedraDAO katedraDao)
        {
            _katedraDao = katedraDao;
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
            System.Console.WriteLine("1: Prikaži sve katedre");
            System.Console.WriteLine("2: Dodaj katedru");
            System.Console.WriteLine("3: Ažuriraj katedru");
            System.Console.WriteLine("4: Izbriši katedru");
            System.Console.WriteLine("5: Prikaži i sortiraj katedre");
            System.Console.WriteLine("0: Zatvori");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllKatedra();
                    break;
                case "2":
                    AddKatedra();
                    break;
                case "3":
                    UpdateKatedra();
                    break;
                case "4":
                    RemoveKatedra();
                    break;
                case "5":
                    ShowAndSortKatedra();
                    break;
            }
        }

        private void ShowAllKatedra()
        {
            PrintKatedra(_katedraDao.GetAllKatedra());
        }

        private void PrintKatedra(List<Katedra> katedra)
        {
            System.Console.WriteLine("Katedra: ");

            foreach (Katedra s in katedra)
            {
                System.Console.WriteLine(s);
            }
        }

        private void AddKatedra()
        {
            Katedra katedra = InputKatedra();
            _katedraDao.AddKatedra(katedra);
            System.Console.WriteLine("Katedra added");
        }

        private Katedra InputKatedra()
        {
            System.Console.WriteLine("Enter sifru katedre: ");
            int sifraKatedre = int.Parse(System.Console.ReadLine() ?? "0");

            System.Console.WriteLine("Enter naziv katedre: ");
            string nazivKatedre = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter sefa katedre: ");
            string sefKatedre = System.Console.ReadLine() ?? string.Empty;

            return new Katedra(sifraKatedre,nazivKatedre,sefKatedre);
            //bez liste trenutno 
        }

        private void UpdateKatedra()
        {
            int id = InputId();
            Katedra katedra = InputKatedra();
            katedra.katedraId = id;
            Katedra? updatedKatedra = _katedraDao.UpdateKatedra(katedra);
            if (updatedKatedra == null)
            {
                System.Console.WriteLine("Katedra not found");
                return;
            }

            System.Console.WriteLine("Katedra updated");
        }

        private int InputId()
        {
            System.Console.WriteLine("Enter katedra id: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveKatedra()
        {
            int id = InputId();
            Katedra? removedKatedra = _katedraDao.RemoveKatedra(id);
            if (removedKatedra is null)
            {
                System.Console.WriteLine("Katedra not found");
                return;
            }

            System.Console.WriteLine("Katedra removed");
        }

        private void ShowAndSortKatedra()
        {
            System.Console.WriteLine("\nEnter page: ");
            int page = ConsoleViewUtils.SafeInputInt();
            System.Console.WriteLine("\nEnter page size: ");
            int pageSize = ConsoleViewUtils.SafeInputInt();
            System.Console.WriteLine("\nEnter sort criteria: ");
            string sortCriteria = System.Console.ReadLine() ?? string.Empty;
            System.Console.WriteLine("\nEnter 0 for ascending, any key for descending: ");
            int sortDirectionInput = ConsoleViewUtils.SafeInputInt();
            SortDirection sortDirection = sortDirectionInput == 0 ? SortDirection.Ascending : SortDirection.Descending;

            PrintKatedra(_katedraDao.GetAllKatedra(page, pageSize, sortCriteria, sortDirection));
        }
    }
}
