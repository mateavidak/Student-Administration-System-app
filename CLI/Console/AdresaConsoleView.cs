using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Console
{
    public class AdresaConsolleView
    {

        private readonly AdresaDAO _adresaDao;

        public AdresaConsolleView(AdresaDAO adresaDao)
        {
            _adresaDao = adresaDao;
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
            System.Console.WriteLine("1: Prikaži sve adrese");
            System.Console.WriteLine("2: Dodaj adresu");
            System.Console.WriteLine("3: Ažuriraj adresu");
            System.Console.WriteLine("4: Izbriši adresu");
            System.Console.WriteLine("5: Prikaži i sortiraj adrese");
            System.Console.WriteLine("0: Zatvori");
        }


        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllAdrese();
                    break;
                case "2":
                    AddAdresa();
                    break;
                case "3":
                    UpdateAdresa();
                    break;
                case "4":
                    RemoveAdresa();
                    break;
                case "5":
                    ShowAndSortAdrese();
                    break;

            }
        }

        private void ShowAllAdrese()
        {
            PrintAdresa(_adresaDao.DobaviSveAdrese());
        }

        private void PrintAdresa(List<Adresa> adrese)
        {
            System.Console.WriteLine("Adrese: ");
            foreach (Adresa a in adrese)
            {
                System.Console.WriteLine(a);
            }
        }

        private void AddAdresa()
        {
            Adresa adresa = InputAdresa();
            _adresaDao.AddAdresa(adresa);
            System.Console.WriteLine("Adresa dodata");
        }

        private Adresa InputAdresa()
        {
            System.Console.WriteLine("Unesite ulicu: ");
            string ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj: ");
            int broj = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite grad: ");
            string grad = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite drzavu: ");
            string drzava = System.Console.ReadLine() ?? string.Empty;

            return new Adresa(ulica, broj, grad, drzava);

        }

        private void UpdateAdresa()
        {
            int id = InputId();
            Adresa adresa = InputAdresa();
            adresa.adresaId = id;
            Adresa? updatedAdresa = _adresaDao.UpdateAdresa(adresa);
            if (updatedAdresa== null)
            {
                System.Console.WriteLine("Adresa nije pronadjena!");
                return;
            }

            System.Console.WriteLine("Adresa updated!");

        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id adrese: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveAdresa()
        {
            int id = InputId();
            Adresa? uklonjenaAdresa = _adresaDao.RemoveAdresa(id);
            if (uklonjenaAdresa is null)
            {
                System.Console.WriteLine("Adresa nije pronadjena!");
                return;
            }

            System.Console.WriteLine("Adresa uklonjena!");
        }


        private void ShowAndSortAdrese()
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

            PrintAdresa(_adresaDao.DobaviSveAdrese(page, pageSize, sortCriteria, sortDirection));
        }
    }

}
