using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.DAO;
using CLI.Model;
using CLI.Observer;

namespace CLI.Controller
{
    public class StudentPredmetController
    {
        private readonly StudentPredmetDAO _studentPredmeti;

        public StudentPredmetController()
        {
            _studentPredmeti = new StudentPredmetDAO();
        }

        public List<StudentPredmet> DobaviSveStudentPredmete()
        {
            return _studentPredmeti.GetAllStudentPredmeti();
        }

        public List<StudentPredmet> DobaviPredmetepoStudentu(int studentId)
        {
            return _studentPredmeti.GetAllStudentPredmeti().Where(ss => ss.IdStudenta == studentId).ToList();

            //  .Where(ss => ss.SubjectId == subjectId).ToList();

        }

        public void Add(StudentPredmet studentPredmet)
        {
            _studentPredmeti.AddStudentPredmet(studentPredmet);
        }

        public void Update(StudentPredmet studentPredmet)
        {
            _studentPredmeti.UpdateStudentPredmet(studentPredmet);
        }

        public void Delete(int id)
        {
            _studentPredmeti.RemoveStudentPredmet(id);
        }

        public void Subscribe(IObserver observer)
        {
            _studentPredmeti.StudentPredmetSubject.Subscribe(observer);
        }

        public void Save()
        {
            _studentPredmeti.Save();
        }
    }
}
