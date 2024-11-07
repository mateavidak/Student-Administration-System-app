using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Storage;

namespace CLI.DAO
{
    public class StudentDAO
    {
        private readonly List<Student> _studenti;
        private readonly Storage<Student> _storage;


        public StudentDAO()
        {
            _storage = new Storage<Student>("student.txt");
            _studenti = _storage.Load();
        }

        private int GenerateId()
        {
            if (_studenti.Count == 0) return 0;
            return _studenti[^1].studentId + 1;
        }

        public Student AddStudent(Student student)
        {
            student.studentId = GenerateId();
            _studenti.Add(student);
            _storage.Save(_studenti);
            return student;
        }

        public Student? UpdateStudent(Student student)
        {
            Student? oldStudent = GetStudentById(student.studentId);
            if (oldStudent is null) return null;

            oldStudent.studentId = student.studentId;
            oldStudent.ime = student.ime;
            oldStudent.prezime = student.prezime;
            oldStudent.datumRodjenja=student.datumRodjenja;
            oldStudent.adresa = student.adresa;
            oldStudent.kontaktTelefon = student.kontaktTelefon;
            oldStudent.emailadresa = student.emailadresa;
            oldStudent.brojIndeksa = student.brojIndeksa;
            oldStudent.trenutnaGodinaStudija = student.trenutnaGodinaStudija;
            oldStudent.status = student.status;
            oldStudent.prosjecnaOcjena = student.prosjecnaOcjena;
            oldStudent.spisakPolozenihIspita = student.spisakPolozenihIspita;
            oldStudent.spisakNepolozenihIspita = student.spisakNepolozenihIspita;
            

            _storage.Save(_studenti);
            return oldStudent;

        }

        public Student? RemoveStudent(int id)
        {
            Student? student = GetStudentById(id);
            if (student == null) return null;

            _studenti.Remove(student);
            _storage.Save(_studenti);
            return student;
        }

        private Student? GetStudentById(int id)
        {
            return _studenti.Find(s => s.studentId == id);
        }

        public List<Student> GetAllStudent()
        {
            return _studenti;
        }

        public List<Student> GetAllStudent(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Student> studenti = _studenti;

            switch (sortCriteria)
            {
                case "Id":
                    studenti = _studenti.OrderBy(x => x.studentId);
                    break;
                case "Ime":
                    studenti = _studenti.OrderBy(x => x.ime);
                    break;
                case "Prezime":
                   studenti = _studenti.OrderBy(x => x.prezime);
                    break;
                case "Trenutna godina studija":
                    studenti = _studenti.OrderBy(x=>x.trenutnaGodinaStudija);
                    break;
            }

            
            if (sortDirection == SortDirection.Descending)
                studenti= studenti.Reverse();

            studenti = studenti.Skip((page - 1) * pageSize).Take(pageSize);

            return studenti.ToList();
        }
    }
}
