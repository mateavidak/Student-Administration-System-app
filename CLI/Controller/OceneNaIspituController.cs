using CLI.DAO;
using CLI.Model;
using CLI.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Controller
{
    public class OceneNaIspituController
    {
        private readonly OcenaNaIspituDAO _ocjene;

        public OceneNaIspituController()
        {
            _ocjene = new OcenaNaIspituDAO();
        }

        public List<OcenaNaIspitu> GetAllOcjenaNaIspitu()
        {
            return _ocjene.GetAllOcjenaNaIspitu();
        }

        public void Add(OcenaNaIspitu ocjena)
        {
            _ocjene.AddOcjena(ocjena);
        }

        public void Delete(int ocjenaId)
        {
            _ocjene.RemoveOcjena(ocjenaId);
        }

        public void Update(OcenaNaIspitu ocjena)
        {
            _ocjene.UpdateOcjena(ocjena);
        }

        public void Subscribe(IObserver observer)
        {
            {
                _ocjene.OceneSubject.Subscribe(observer);
            }
        }


        public double GradeAverage(int studentid)
        {
            return _ocjene.getAverageGrade(studentid);
        }

        public List<OcenaNaIspitu> GetOcjeneByStudentId(int studentId)
        {
            return _ocjene.GetByStudentId(studentId);
        }

        public void PonistiOcjenu(OcenaNaIspitu ocena)
        {
            _ocjene.RemoveOcjena(ocena.OcjenaId);

            var studentController = new StudentController();
            var sviStudenti = studentController.GetAllStudent(); 

            var student = sviStudenti.FirstOrDefault(s => s.StudentId== ocena.StudentKojiJePolozioIspit);
            var predmetController = new PredmetController();
            var sviPredmeti = predmetController.DobaviSvePredmete();
            var predmet = sviPredmeti.FirstOrDefault(p => p.PredmetId == ocena.PredmetId);

            if (student != null && predmet != null)
            {
                if (!student.SpisakNepolozenihIspita.Any(p => p.Sifra == predmet.Sifra))
                {
                    student.SpisakNepolozenihIspita.Add(predmet);
                }
            }

        }
    }
}
