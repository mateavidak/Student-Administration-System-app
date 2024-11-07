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
            System.Console.WriteLine("\nChoose an option: ");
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


            System.Console.WriteLine("Enter phone: ");
            string kontaktTelefon = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter email: ");
            string emailadresa = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter index number: ");
            int brojIndeksa = int.Parse(System.Console.ReadLine() ?? "0");

            System.Console.WriteLine("Enter study year: ");
            int trenutnaGodinaStudija = int.Parse(System.Console.ReadLine() ?? "0");

            System.Console.WriteLine("Enter average grade: ");
            double prosjecnaOcjena = float.Parse(System.Console.ReadLine() ?? string.Empty ?? "0");

            System.Console.WriteLine("Enter status (B/S): ");
            string akojestatus = System.Console.ReadLine() ?? string.Empty;
            Status status;

            if (akojestatus == "S")
            {
                status = Status.S;
            }
            else
            {
                status = Status.B;
            }

            return new Student(prezime, ime, datumRodjenja, adresa, kontaktTelefon, emailadresa, brojIndeksa, trenutnaGodinaStudija, prosjecnaOcjena,status);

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
