using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Observer;
using CLI.Storage;

namespace CLI.DAO
{
    public class StudentDAO
    {
        private readonly List<Student> _studenti;
        private readonly Storage<Student> _storage;

        public Subject StudentSubject;

        public StudentDAO()
        {
            _storage = new Storage<Student>("student.txt");
            _studenti = _storage.Load();

            StudentSubject = new Subject();

        }

        private int GenerateId()
        {
            if (_studenti.Count == 0) return 0;
            return _studenti[^1].StudentId + 1;
        }

        public Student AddStudent(Student student)
        {
            student.StudentId = GenerateId();

            AdresaDAO adresaDAO = new AdresaDAO();
            student.Adresa.AdresaId = adresaDAO.GenerateId()-1;

            IndeksDAO indeksDAO = new IndeksDAO();
            student.Indeks.IndeksId = indeksDAO.GenerateId()-1;

            _studenti.Add(student);

            _storage.Save(_studenti);
            StudentSubject.NotifyObservers();

            return student;
        }

        public Student? UpdateStudent(Student student)
        {
            Student? oldStudent = GetStudentById(student.StudentId);
            if (oldStudent is null) return null;

            oldStudent.StudentId = student.StudentId;
            oldStudent.Ime = student.Ime;
            oldStudent.Prezime = student.Prezime;
            oldStudent.DatumRodjenja=student.DatumRodjenja;
            oldStudent.Adresa = student.Adresa;
            oldStudent.KontaktTelefon = student.KontaktTelefon;
            oldStudent.EmailAdresa = student.EmailAdresa;
            oldStudent.Indeks = student.Indeks;
            oldStudent.TrenutnaGodinaStudija = student.TrenutnaGodinaStudija;
            oldStudent.Status = student.Status;
           // oldStudent.ProsjecnaOcjena = student.ProsjecnaOcjena;
            oldStudent.SpisakPolozenihIspita = student.SpisakPolozenihIspita;
            oldStudent.SpisakNepolozenihIspita = student.SpisakNepolozenihIspita;
            

            _storage.Save(_studenti);
            StudentSubject.NotifyObservers();

            return oldStudent;

        }

        public Student? RemoveStudent(int id)
        {
            Student? student = GetStudentById(id);
            if (student == null) return null;

            if (student.Adresa != null)
            {
                AdresaDAO adresaDAO = new AdresaDAO();

                // Proveri da li je adresa povezana sa drugim studentima
                bool isShared = _studenti.Any(s => s.Adresa?.AdresaId == student.Adresa.AdresaId && s.StudentId != student.StudentId);

                if (!isShared)
                {
                    adresaDAO.RemoveAdresa(student.Adresa.AdresaId);
                }
            }

            if (student.Indeks != null)
            {
                IndeksDAO indeksDAO = new IndeksDAO();

               
                bool isShared = _studenti.Any(s => s.Indeks?.IndeksId == student.Indeks.IndeksId && s.IndeksId != student.IndeksId);

                if (!isShared)
                {
                    indeksDAO.RemoveIndeks(student.Indeks.IndeksId);
                }
            }

            OcenaNaIspituDAO ocenaDAO = new OcenaNaIspituDAO();
            var sveOcene = ocenaDAO.GetAllOcjenaNaIspitu();
            var oceneZaBrisanje = sveOcene.Where(o => o.StudentKojiJePolozioIspit == student.StudentId).ToList();

            foreach (var ocena in oceneZaBrisanje)
            {
                ocenaDAO.RemoveOcjena(ocena.OcjenaId);
            }

            StudentPredmetDAO spDAO = new StudentPredmetDAO();
            var sveVeze = spDAO.GetAllStudentPredmeti();
            var vezeZaBrisanje = sveVeze.Where(v => v.IdStudenta == student.StudentId).ToList();

            foreach (var veza in vezeZaBrisanje)
            {
                spDAO.RemoveStudentPredmet(veza.Id);
            }
            _studenti.Remove(student);
            _storage.Save(_studenti);
            StudentSubject.NotifyObservers();

            return student;
        }

        private Student? GetStudentById(int id)
        {
            return _studenti.Find(s => s.StudentId == id);
        }

        public List<Student> GetAllStudent()
        {
            return _studenti;
        }


        public void Save()
        {
            _storage.Save(_studenti);
        }
    }
}
