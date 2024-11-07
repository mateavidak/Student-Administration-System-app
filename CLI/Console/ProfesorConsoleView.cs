using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.DAO;
using CLI.Model;

namespace CLI.Console
{
    public class ProfesorConsoleView
    {

        private readonly ProfesorDAO _profesorDao;
       
        public ProfesorConsoleView(ProfesorDAO profesorDao)
        {
            _profesorDao = profesorDao;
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
            System.Console.WriteLine("1: Prikaži sve profesore");
            System.Console.WriteLine("2: Dodaj profesor");
            System.Console.WriteLine("3: Ažuriraj profesor");
            System.Console.WriteLine("4: Izbriši profesor");
            System.Console.WriteLine("5: Prikaži i sortiraj profesore");
            System.Console.WriteLine("0: Zatvori");
        }


        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllProfesors();
                    break;
                case "2":
                    AddProfesor();
                    break;
                case "3":
                    UpdateProfesor();
                    break;
                case "4":
                    RemoveProfesor();
                    break;
                case "5":
                    ShowAndSortProfesors();
                    break;

            }
        }

        private void ShowAllProfesors()
        {
            PrintProfesors(_profesorDao.DobaviSveProfesore());
        }

        private void PrintProfesors(List<Profesor> profesori)
        {
            System.Console.WriteLine("Profesors: ");
            foreach (Profesor p in profesori)
            {
                System.Console.WriteLine(p);
            }
        }

        private void AddProfesor()
        {
            Profesor profesor = InputProfesor();
            _profesorDao.AddProfesor(profesor);
            System.Console.WriteLine("Profesor dodat");
        }

        private Profesor InputProfesor()
        {
            System.Console.WriteLine("Unesite prezime profesora: ");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ime profesora: ");
            string ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite datum rodjenja profesora: ");
            DateOnly datum = ConsoleViewUtils.SafeInputDate();

            System.Console.WriteLine("Unesite adresu  profesora: ");


            System.Console.WriteLine("Enter address: ");
            System.Console.WriteLine("Enter id: ");
            int adresaid = ConsoleViewUtils.SafeInputInt();
            System.Console.WriteLine("Enter state: ");
            string drzava = System.Console.ReadLine();
            System.Console.WriteLine("Enter city: ");
            string grad = System.Console.ReadLine();
            System.Console.WriteLine("Enter street: ");
            string ulica = System.Console.ReadLine();
            System.Console.WriteLine("Enter address(number): ");
            int broj = ConsoleViewUtils.SafeInputInt();

            Adresa adresa = new Adresa(adresaid, ulica, broj, grad, drzava);
            System.Console.WriteLine("Unesite broj telefona profesora: ");
            string telefon = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite email profesora: ");
            string email = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj licne karte profesora: ");
            string licna_karta = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite zvanje profesora: ");
            string zvanje = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite godine staza profesora: ");
            int staz = ConsoleViewUtils.SafeInputInt();

          
            return new Profesor(prezime, ime, datum, adresa, telefon, email, licna_karta, zvanje, staz);

        }

        private void UpdateProfesor()
        {
            int id = InputId();
            Profesor profesor = InputProfesor();
            profesor.profId = id;
            Profesor? updatedProfesor = _profesorDao.UpdateProfesor(profesor);
            if (updatedProfesor == null)
            {
                System.Console.WriteLine("Profesor nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Profesor updated!");

        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id profesora: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveProfesor()
        {
            int id = InputId();
            Profesor? uklonjenProfesor = _profesorDao.RemoveProfesor(id);
            if(uklonjenProfesor is null)
            {
                System.Console.WriteLine("Profesor nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Profesor uklonjen!");
        }


        private void ShowAndSortProfesors()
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

            PrintProfesors(_profesorDao.DobaviSveProfesore(page, pageSize, sortCriteria, sortDirection));
        }
    }

}
