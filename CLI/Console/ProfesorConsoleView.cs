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
            }
        }

        private void ShowAllProfesors()
        {
            PrintProfesors(_profesorDao.DobaviSveProfesore());
        }

        private void PrintProfesors(List<Profesor> profesori)
        {
            System.Console.WriteLine("Profesori: ");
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
            string Prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ime profesora: ");
            string Ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite datum rodjenja profesora: ");
            DateOnly Datum = ConsoleViewUtils.SafeInputDate();

            //System.Console.WriteLine("Unesite adresu  profesora: ");

            System.Console.WriteLine("Unesite ulicu: ");
            string Ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj: ");
            string Broj = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite grad: ");
            string Grad = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite drzavu: ");
            string Drzava = System.Console.ReadLine() ?? string.Empty;

            Adresa Adresa = new Adresa(Ulica, Broj, Grad, Drzava);
            System.Console.WriteLine("Unesite broj telefona profesora: ");
            string Telefon = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite email profesora: ");
            string Email = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj licne karte profesora: ");
            string LicnaKarta = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite zvanje profesora: ");
            string Zvanje = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite godine staza profesora: ");
            int Staz = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite id katedre: ");
            int KatedraID = ConsoleViewUtils.SafeInputInt();

            return new Profesor(Prezime, Ime, Datum, Adresa, Telefon, Email, LicnaKarta, Zvanje, Staz,KatedraID);

        }

        private void UpdateProfesor()
        {
            int id = InputId();
            Profesor profesor = InputProfesor();
            profesor.ProfId = id;
            Profesor? updatedProfesor = _profesorDao.UpdateProfesor(profesor);
            if (updatedProfesor == null)
            {
                System.Console.WriteLine("Profesor nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Profesor azuriran!");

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
    }

}
