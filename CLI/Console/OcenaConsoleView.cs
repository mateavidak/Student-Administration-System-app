using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Console
{
    public class OcenaConsolleView
    {

        private readonly OcenaNaIspituDAO _ocenaDao;

        public OcenaConsolleView(OcenaNaIspituDAO ocenaDao)
        {
            _ocenaDao = ocenaDao;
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
            System.Console.WriteLine("1: Prikaži sve ocene");
            System.Console.WriteLine("2: Dodaj ocenu");
            System.Console.WriteLine("3: Ažuriraj ocenu");
            System.Console.WriteLine("4: Izbriši ocenu");
            System.Console.WriteLine("5: Prikaži i sortiraj ocene");
            System.Console.WriteLine("0: Zatvori");
        }


        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllOcene();
                    break;
                case "2":
                    AddOcena();
                    break;
                case "3":
                    UpdateOcena();
                    break;
                case "4":
                    RemoveOcena();
                    break;
                case "5":
                    ShowAndSortOcene();
                    break;

            }
        }

        private void ShowAllOcene()
        {
            PrintOcene(_ocenaDao.GetAllOcjenaNaIspitu());
        }

        private void PrintOcene(List<OcenaNaIspitu> ocene)
        {
            System.Console.WriteLine("Ocene: ");
            foreach (OcenaNaIspitu o in ocene)
            {
                System.Console.WriteLine(o);
            }
        }

        private void AddOcena()
        {
            OcenaNaIspitu ocena = InputOcena();
            _ocenaDao.AddOcjena(ocena);
            System.Console.WriteLine("Ocena dodata");
        }

        private OcenaNaIspitu InputOcena()
        {
            System.Console.WriteLine("Unesite studenta koji je polozio ispit: ");
            string student = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite predmet: ");
            string predmet = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite brojcanu vrednost ocene: ");
            int vrednost = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite datum polaganja ispita: ");
            DateOnly datum = ConsoleViewUtils.SafeInputDate();

            System.Console.WriteLine("Unesite ocenu (sest/sedam/osam/devet/deset): ");
            string akojeocena = System.Console.ReadLine() ?? string.Empty;
            Ocjene ocena;

            if (!Enum.TryParse(akojeocena, out Ocjene ocene))
            {
                System.Console.WriteLine("Error!");
                throw new ArgumentException("Uneli ste nevažeću vrednost ocene.");
            }
            else
            {
                if (akojeocena == "sest")
                {
                    ocena = Ocjene.sest;
                }
                else if (akojeocena == "sedam")
                {
                    ocena = Ocjene.sedam;
                }
                else if (akojeocena == "osam")
                {
                    ocena = Ocjene.osam;
                }
                else if (akojeocena == "devet")
                {
                    ocena = Ocjene.devet;
                }
                else
                {
                    ocena = Ocjene.deset;
                }
            }

                return new OcenaNaIspitu(student, predmet, vrednost, datum, ocena);
            
        }

        private void UpdateOcena()
        {
            int id = InputId();
            OcenaNaIspitu ocena = InputOcena();
            ocena.ocjenaId = id;
            OcenaNaIspitu? updatedOcena = _ocenaDao.UpdateOcjena(ocena);
            if (updatedOcena == null)
            {
                System.Console.WriteLine("Ocena nije pronadjena!");
                return;
            }

            System.Console.WriteLine("Ocena updated!");

        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id ocene: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveOcena()
        {
            int id = InputId();
            OcenaNaIspitu? uklonjenaOcena = _ocenaDao.RemoveOcjena(id);
            if (uklonjenaOcena is null)
            {
                System.Console.WriteLine("Ocena nije pronadjena!");
                return;
            }

            System.Console.WriteLine("Ocena uklonjena!");
        }


        private void ShowAndSortOcene()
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

            PrintOcene(_ocenaDao.GetAllOcjena(page, pageSize, sortCriteria, sortDirection));
        }
    }

}

