using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using CLI.DAO;
using CLI.Model;

namespace CLI.Console
{
    public class PredmetConsolleView
    {

        private readonly PredmetDAO _predmetDao;

        public PredmetConsolleView(PredmetDAO predmetDao)
        {
            _predmetDao = predmetDao;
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
            System.Console.WriteLine("1: Prikaži sve predmete");
            System.Console.WriteLine("2: Dodaj predmet");
            System.Console.WriteLine("3: Ažuriraj predmet");
            System.Console.WriteLine("4: Izbriši predmet");
            System.Console.WriteLine("0: Zatvori");
        }


        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllPredmeti();
                    break;
                case "2":
                    AddPredmet();
                    break;
                case "3":
                    UpdatePredmet();
                    break;
                case "4":
                    RemovePredmet();
                    break;

            }
        }

        private void ShowAllPredmeti()
        {
            PrintPredmet(_predmetDao.DobaviSvePredmete());
        }

        private void PrintPredmet(List<Predmet> predmeti)
        {
            System.Console.WriteLine("Predmeti: ");
            foreach (Predmet p in predmeti)
            {
                System.Console.WriteLine(p);
            }
        }

        private void AddPredmet()
        {
            Predmet predmet = InputPredmet();
            _predmetDao.AddPredmet(predmet);
            System.Console.WriteLine("Predmet dodat");
        }

        private Predmet InputPredmet()
        {
            System.Console.WriteLine("Unesite sifru predmeta: ");
            string sifra = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite naziv predmeta: ");
            string naziv = System.Console.ReadLine() ?? string.Empty;


            System.Console.WriteLine("Unesite semestar (Letnji/Zimski): ");
            string akojesemestar = System.Console.ReadLine() ?? string.Empty;
            Semestar semestar;

            if (!Enum.TryParse(akojesemestar, out Semestar semestri))
            {
                System.Console.WriteLine("Greska: Uneli ste nevzacu vrednost semestra");
                throw new ArgumentException("Greska");
            }
            else if (int.TryParse(akojesemestar, out _))
            {
               
                System.Console.WriteLine("Greska: Semestar moze biti samo Letnji ili Zimski");
                throw new ArgumentException("Greska");
            }
            else
            {

                if (akojesemestar == "Letnji")
                {
                    semestar = Semestar.Letnji;
                }
                else
                {
                    semestar = Semestar.Zimski;
                }
            }



            System.Console.WriteLine("Unesite godinu izvodjenja predmeta: ");
            int god = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite profId: ");
            int profId = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite prezime koji predaje predmet: ");
            string Prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ime koji predaje predmet: ");
            string Ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite datum rodjenja profesora: ");
            DateOnly Datum = ConsoleViewUtils.SafeInputDate();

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

            System.Console.WriteLine("Unesite katedru profesora: ");
            int KatedraID = ConsoleViewUtils.SafeInputInt();

            Profesor profesor = new Profesor(profId, Prezime, Ime, Datum, Adresa, Telefon, Email, LicnaKarta, Zvanje, Staz, KatedraID);

            System.Console.WriteLine("Unesite espb bodove za predmet: ");
            int espb = ConsoleViewUtils.SafeInputInt();


            return new Predmet(sifra, naziv, semestar, god, profesor, espb);

        }

        private void UpdatePredmet()
        {
            int id = InputId();
            Predmet predmet = InputPredmet();
            predmet.PredmetId = id;
            Predmet? updatedPredmet = _predmetDao.UpdatePredmet(predmet);
            if (updatedPredmet == null)
            {
                System.Console.WriteLine("Predmet nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Predmet updated!");

        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id predmeta: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemovePredmet()
        {
            int id = InputId();
            Predmet? uklonjenPredmet = _predmetDao.RemovePredmet(id);
            if (uklonjenPredmet is null)
            {
                System.Console.WriteLine("Predmet nije pronadjen!");
                return;
            }

            System.Console.WriteLine("Predmet uklonjen!");
        }
    }

}
