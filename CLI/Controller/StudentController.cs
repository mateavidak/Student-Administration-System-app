using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using CLI.Observer;
using CLI.DAO;

namespace CLI.Controller
{
    public class StudentController
    {

        private readonly StudentDAO _students;

        public StudentController()
        {
            _students = new StudentDAO();
        }

        public List<Student> GetAllStudent()
        {
            return _students.GetAllStudent();
        }

        public void Add(Student student)
        {
            _students.AddStudent(student);
        }

        public void Delete(int studentId)
        {
            _students.RemoveStudent(studentId);
        }

        public void Update(Student student)
        {
            _students.UpdateStudent(student);
        }
        //studentsubject i za id mzd

        public void Subscribe(IObserver observer)
        {
            {
                _students.StudentSubject.Subscribe(observer);
            }
        }


        public void Save()
        {
            _students.Save();
        }



        public List<Student> GetStudentByText(string searchText)
        {
            // Umesto direktne dodele StudentDAO objektu, pozovi metodu koja vraća listu studenata
            var students = _students.GetAllStudent(); // Pretpostavljamo da metoda GetStudents vraća List<Student>

            // Sada koristi LINQ za filtriranje studenata
            //var filteredStudents = students.Where(s =>
            //    s.Ime.ToLower().Contains(searchText.ToLower()) ||
            //    s.Prezime.ToLower().Contains(searchText.ToLower()) ||
            //    s.EmailAdresa.ToLower().Contains(searchText.ToLower()) ||
            //    s.Indeks.ToLower().Contains(searchText.ToLower())//ya indeks
            //).ToList();

            var filteredStudents = students.Where(s =>
            (s.Ime?.ToLower() ?? "").Contains(searchText.ToLower()) ||
            (s.Prezime?.ToLower() ?? "").Contains(searchText.ToLower()) ||
            (s.EmailAdresa?.ToLower() ?? "").Contains(searchText.ToLower()) ||
            (s.Indeks?.OznakaSmjera?.ToLower() ?? "").Contains(searchText.ToLower()) || // Pretraga po OznakaSmjera
            (s.Indeks?.BrojUpisa.ToString()?.ToLower() ?? "").Contains(searchText.ToLower()) || // Pretraga po BrojUpisa
            (s.Indeks?.GodinaUpisa.ToString()?.ToLower() ?? "").Contains(searchText.ToLower()) // Pretraga po GodinaUpisa
            ).ToList();


            return filteredStudents;
        }


    }
}
