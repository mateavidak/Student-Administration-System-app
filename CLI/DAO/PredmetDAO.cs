using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Storage;
using CLI.Observer;

namespace CLI.DAO
{
    public class PredmetDAO
    {
        private readonly List<Predmet> _predmeti;
        private readonly Storage<Predmet> _storage;

        public Subject PredmetSubject;

        public PredmetDAO()
        {
            _storage = new Storage<Predmet>("predmeti.txt");
            _predmeti = _storage.Load();

            PredmetSubject = new Subject();
            ProfesorDAO profesorDAO = new ProfesorDAO();

        }

        private int GenerateId()
        {
            if (_predmeti.Count == 0) return 0;
            return _predmeti[^1].PredmetId + 1;
        }

        public Predmet AddPredmet(Predmet predmet)
        {
            predmet.PredmetId = GenerateId();
            _predmeti.Add(predmet);
            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();

            return predmet;
        }

        public Predmet? UpdatePredmet(Predmet predmet)
        {
            Predmet? stariPredmet = GetPredmetById(predmet.PredmetId);
            if (stariPredmet is null) return null;

            stariPredmet.PredmetId = predmet.PredmetId;
            stariPredmet.Sifra = predmet.Sifra;
            stariPredmet.Naziv = predmet.Naziv; 
            stariPredmet.Semestar = predmet.Semestar;
            stariPredmet.GodinaIzvodjenjaPredmeta = predmet.GodinaIzvodjenjaPredmeta;
            stariPredmet.Profesor = predmet.Profesor;
            stariPredmet.Espb = predmet.Espb;
            stariPredmet.Polozili = predmet.Polozili;
            stariPredmet.NisuPolozili = predmet.NisuPolozili;

            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();


            return stariPredmet;
        }

        public Predmet? RemovePredmet(int Id)
        {
            Predmet? predmeti = GetPredmetById(Id);

            if (predmeti is null) return null;

            StudentPredmetDAO spDAO = new StudentPredmetDAO();
            var sveVeze = spDAO.GetAllStudentPredmeti();
            var vezeZaBrisanje = sveVeze.Where(v => v.IdPredmeta == predmeti.PredmetId).ToList();

            foreach (var veza in vezeZaBrisanje)
            {
                spDAO.RemoveStudentPredmet(veza.Id);
            }
            _predmeti.Remove(predmeti);
            _storage.Save(_predmeti);
            PredmetSubject.NotifyObservers();

            return predmeti;
        }

        public Predmet? GetPredmetById(int id)
        {
            return _predmeti.Find(p => p.PredmetId == id);
        }

        public List<Predmet> DobaviSvePredmete()
        {
            return _predmeti;
        }

        public void Save()
        {
            _storage.Save(_predmeti);
        }
    }
}
