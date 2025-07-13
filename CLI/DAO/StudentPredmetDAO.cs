using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using CLI.Observer;
using CLI.Storage;
using System.Xml.Linq;

namespace CLI.DAO
{
    public class StudentPredmetDAO
    {
        private readonly List<StudentPredmet> _studentPredmeti;
        private readonly Storage<StudentPredmet> _storage;

        public Subject StudentPredmetSubject;

        public StudentPredmetDAO()
        {
            _storage = new Storage<StudentPredmet>("studentPredmet.txt");
            _studentPredmeti = _storage.Load();

            StudentPredmetSubject = new Subject();
        }

        private int GenerateId()
        {
            if (_studentPredmeti.Count == 0) return 0;
            return _studentPredmeti[^1].Id + 1;
        }

        public StudentPredmet AddStudentPredmet(StudentPredmet sp)
        {
            sp.Id = GenerateId();

            _studentPredmeti.Add(sp);

            _storage.Save(_studentPredmeti);
            StudentPredmetSubject.NotifyObservers();

            return sp;
        }

        public StudentPredmet? UpdateStudentPredmet(StudentPredmet sp)
        {
            var oldSP = GetStudentPredmetById(sp.Id);
            if (oldSP == null) return null;

            oldSP.Id = sp.Id;
            oldSP.IdStudenta = sp.IdStudenta;
            oldSP.IdPredmeta = sp.IdPredmeta;

            _storage.Save(_studentPredmeti);
            StudentPredmetSubject.NotifyObservers();

            return oldSP;
        }

        public StudentPredmet? RemoveStudentPredmet(int id)
        {
            var sp = GetStudentPredmetById(id);
            if (sp == null) return null;

            _studentPredmeti.Remove(sp);
            _storage.Save(_studentPredmeti);
            StudentPredmetSubject.NotifyObservers();

            return sp;
        }

        private StudentPredmet? GetStudentPredmetById(int id)
        {
            //return _studentPredmeti.Find(sp => sp.IdStudenta == id);
            return _studentPredmeti.Find(sp => sp.Id == id); // <- ispravno

        }

        public List<StudentPredmet> GetAllStudentPredmeti()
        {
            return _studentPredmeti;
        }

        public void Save()
        {
            _storage.Save(_studentPredmeti);
        }
    }
}
