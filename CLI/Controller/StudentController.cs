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



    }
}
