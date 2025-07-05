using CLI.Model;
using CLI.Observer;
using CLI.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CLI.DAO
{
    public class OcenaNaIspituDAO
    {
        private readonly List<OcenaNaIspitu> _ocjene;
        private readonly Storage<OcenaNaIspitu> _storage;

        public Subject OceneSubject;


        public OcenaNaIspituDAO()
        {
            _storage = new Storage<OcenaNaIspitu>("ocene.txt");
            _ocjene = _storage.Load();
            OceneSubject = new Subject();

        }

        private int GenerateId()
        {
            if (_ocjene.Count == 0) return 0;
            return _ocjene[^1].OcjenaId + 1;
        }

        public OcenaNaIspitu AddOcjena(OcenaNaIspitu ocjena)
        {
            ocjena.OcjenaId = GenerateId();
            _ocjene.Add(ocjena);
            _storage.Save(_ocjene);
            OceneSubject.NotifyObservers();

            return ocjena;
        }

        public OcenaNaIspitu? UpdateOcjena(OcenaNaIspitu ocjena)
        {
            OcenaNaIspitu? oldOcjena = GetOcjenaById(ocjena.OcjenaId);
            if (oldOcjena is null) return null;

            oldOcjena.OcjenaId = ocjena.OcjenaId;
            oldOcjena.StudentKojiJePolozioIspit = ocjena.StudentKojiJePolozioIspit;
            oldOcjena.PredmetId = ocjena.PredmetId;
            oldOcjena.Ocjene = ocjena.Ocjene;
            _storage.Save(_ocjene);
            OceneSubject.NotifyObservers();

            return oldOcjena;
        }

        public OcenaNaIspitu? RemoveOcjena(int id)
        {
            OcenaNaIspitu? ocjena = GetOcjenaById(id);
            if (ocjena == null) return null;

            _ocjene.Remove(ocjena);
            _storage.Save(_ocjene);
            OceneSubject.NotifyObservers();

            return ocjena;
        }

        private OcenaNaIspitu? GetOcjenaById(int id)
        {
            return _ocjene.Find(o => o.OcjenaId == id);
        }
        public double getAverageGrade(int studentid)
        {
            var polozene = _ocjene
                .Where(o => o.StudentKojiJePolozioIspit == studentid && (int)o.Ocjene >= 6)
            .ToList();

            if (polozene.Count == 0)
                return 5.0; 

            return polozene.Average(o =>(int) o.Ocjene);
        }

        public List<OcenaNaIspitu>GetByStudentId(int studentid)
        {
         
      
            return _ocjene.Where(o => o.StudentKojiJePolozioIspit == studentid).ToList();
      

        }
        public List<OcenaNaIspitu> GetAllOcjenaNaIspitu()
        {
            return _ocjene;
        }
    }
}
