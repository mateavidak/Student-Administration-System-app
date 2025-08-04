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
            System.Console.WriteLine("Unesite broj id: ");
            int indeksId = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite oznaku smera: ");
            string oznaka = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj upisa: ");
            int brUpisa = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite godinu upisa: ");
            int godUpisa = ConsoleViewUtils.SafeInputInt();

            return new Indeks(indeksId,oznaka, brUpisa, godUpisa);

        }

        private void UpdateIndeks()
        {
            int id = InputId();
            Indeks indeks = InputIndeks();
            indeks.IndeksId = id;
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
    }

}
