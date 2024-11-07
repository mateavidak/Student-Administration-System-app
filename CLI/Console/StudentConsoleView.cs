using CLI.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using System.Net;

namespace CLI.Console
{
    public class StudentConsoleView
    {
        private readonly StudentDAO _studentDao;

        public StudentConsoleView(StudentDAO studentDao)
        {
            _studentDao = studentDao;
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
            System.Console.WriteLine("1: Prikaži sve studente");
            System.Console.WriteLine("2: Dodaj studenta");
            System.Console.WriteLine("3: Ažuriraj studenta");
            System.Console.WriteLine("4: Izbriši studenta");
            System.Console.WriteLine("5: Prikaži i sortiraj studente");
            System.Console.WriteLine("0: Zatvori");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllStudents();
                    break;
                case "2":
                    AddStudent();
                    break;
                case "3":
                    UpdateStudent();
                    break;
                case "4":
                    RemoveStudent();
                    break;
                case "5":
                    ShowAndSortStudents();
                    break;
            }
        }

        private void ShowAllStudents()
        {
            PrintStudents(_studentDao.GetAllStudent());
        }

        private void PrintStudents(List<Student> students)
        {
            System.Console.WriteLine("Students: ");
    
            foreach (Student s in students)
            {
                System.Console.WriteLine(s);
            }
        }

        private void AddStudent()
        {
            Student student = InputStudent();
            _studentDao.AddStudent(student);
            System.Console.WriteLine("Student added");
        }

        private Student InputStudent()
        {
            System.Console.WriteLine("Enter student last name: ");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter name: ");
            string ime = System.Console.ReadLine() ?? string.Empty;
            
            System.Console.WriteLine("Enter birth date: ");
            DateOnly datumRodjenja = DateOnly.Parse(System.Console.ReadLine() ?? throw new ArgumentNullException());

            System.Console.WriteLine("Enter address:");

            System.Console.Write("Street: ");
            string ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Number: ");
            int broj = int.Parse(System.Console.ReadLine() ?? "0");

            System.Console.Write("City: ");
            string grad = System.Console.ReadLine() ?? string.Empty;

            System.Console.Write("Country: ");
            string drzava = System.Console.ReadLine() ?? string.Empty;

            // Kreiranje objekta klase Adresa
            Adresa adresa = new Adresa(ulica, broj, grad, drzava);

            System.Console.WriteLine("Enter phone: ");
            string kontaktTelefon = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter email: ");
            string emailadresa = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter index : ");
            System.Console.WriteLine("Unesite oznaku smera: ");
            string oznaka = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj upisa: ");
            int brUpisa = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite godinu upisa: ");
            int godUpisa = ConsoleViewUtils.SafeInputInt();

            Indeks indeks= new Indeks(oznaka, brUpisa, godUpisa);

            System.Console.WriteLine("Enter study year: ");
            int trenutnaGodinaStudija = int.Parse(System.Console.ReadLine() ?? "0");

            System.Console.WriteLine("Enter average grade: ");
            double prosjecnaOcjena = float.Parse(System.Console.ReadLine() ?? string.Empty ?? "0");

            System.Console.WriteLine("Enter status (B/S): ");
            string akojestatus = System.Console.ReadLine() ?? string.Empty;
            Status status;

            if (!Enum.TryParse(akojestatus, out Status statusi))
            {
                System.Console.WriteLine("Greska: Uneli ste nevzacu vrednost statusa");
                throw new ArgumentException("Greska");
            }
            else if (int.TryParse(akojestatus, out _))
            {

                System.Console.WriteLine("Greska: Status moze biti samo B ili S");
                throw new ArgumentException("Greska");
            }

            if (akojestatus == "S")
            {
                status = Status.S;
            }
            else
            {
                status = Status.B;
            }

            return new Student(prezime, ime, datumRodjenja, adresa, kontaktTelefon, emailadresa, indeks, trenutnaGodinaStudija, prosjecnaOcjena,status);

        }

        private void UpdateStudent()
        {
            int id = InputId();
            Student student = InputStudent();
            student.studentId = id;
            Student? updatedStudent = _studentDao.UpdateStudent(student);
            if (updatedStudent == null)
            {
                System.Console.WriteLine("Student not found");
                return;
            }

            System.Console.WriteLine("Student updated");
        }

        private int InputId()
        {
            System.Console.WriteLine("Enter student id: ");
            return ConsoleViewUtils.SafeInputInt();
        }

        private void RemoveStudent()
        {
            int id = InputId();
            Student? removedStudent = _studentDao.RemoveStudent(id);
            if (removedStudent is null)
            {
                System.Console.WriteLine("Student not found");
                return;
            }

            System.Console.WriteLine("Student removed");
        }

        private void ShowAndSortStudents()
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

            PrintStudents(_studentDao.GetAllStudent(page, pageSize, sortCriteria, sortDirection));
        }
    }
}
