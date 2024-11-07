using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Console
{
    public class IndeksConsolleView
    {

        private readonly IndeksDAO _indeksDao;

        public IndeksConsolleView(IndeksDAO indeksDao)
        {
            _indeksDao = indeksDao;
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
            System.Console.WriteLine("1: Prikaži sve indekse");
            System.Console.WriteLine("2: Dodaj indeks");
            System.Console.WriteLine("3: Ažuriraj indeks");
            System.Console.WriteLine("4: Izbriši indeks");
            System.Console.WriteLine("5: Prikaži i sortiraj indekse");
            System.Console.WriteLine("0: Zatvori");
        }


        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllIndeksi();
                    break;
                case "2":
                    AddIndeks();
                    break;
                case "3":
                    UpdateIndeks();
                    break;
                case "4":
                    RemoveIndeks();
                    break;
                case "5":
                    ShowAndSortIndeksi();
                    break;

            }
        }

        private void ShowAllIndeksi()
        {
            PrintIndeks(_indeksDao.DobaviSveIndekse());
        }

        private void PrintIndeks(List<Indeks> indeksi)
        {
            System.Console.WriteLine("Indeksi: ");
            foreach (Indeks i in indeksi)
            {
                System.Console.WriteLine(i);
            }
        }

        private void AddIndeks()
        {
            Indeks indeks = InputIndeks();
            _indeksDao.AddIndeks(indeks);
            System.Console.WriteLine("Indeks dodat");
        }

        private Indeks InputIndeks()
        {
            System.Console.WriteLine("Unesite oznaku smera: ");
            string oznaka = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj upisa: ");
            int brUpisa = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite godinu upisa: ");
            int godUpisa = ConsoleViewUtils.SafeInputInt();

            return new Indeks(oznaka, brUpisa, godUpisa);

        }

        private void UpdateIndeks()
        {
            int id = InputId();
            Indeks indeks = InputIndeks();
            indeks.indeksId = id;
            Indeks? updatedIndeks = _indeksDao.UpdateIndeks(indeks);
            if (updatedIndeks == null)
            {
                System.Console.WriteLine("Indeks nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Indeks updated!");

        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id indeksa: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveIndeks()
        {
            int id = InputId();
            Indeks? uklonjenIndeks = _indeksDao.RemoveIndeks(id);
            if (uklonjenIndeks is null)
            {
                System.Console.WriteLine("Indeks nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Indeks uklonjen!");
        }


        private void ShowAndSortIndeksi()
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

            PrintIndeks(_indeksDao.DobaviSveIndekse(page, pageSize, sortCriteria, sortDirection));
        }
    }

}
