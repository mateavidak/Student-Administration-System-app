using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Storage;

namespace CLI.DAO
{
    public class PredmetDAO
    {
        private readonly List<Predmet> _predmeti;
        private readonly Storage<Predmet> _storage;

        public PredmetDAO()
        {
            _storage = new Storage<Predmet>("predmeti.txt");
            _predmeti = _storage.Load();
        }

        private int GenerateId()
        {
            if (_predmeti.Count == 0) return 0;
            return _predmeti[^1].predmetId + 1;
        }

        public Predmet AddPredmet(Predmet predmet)
        {
            predmet.predmetId = GenerateId();
            _predmeti.Add(predmet);
            _storage.Save(_predmeti);

            return predmet;
        }

        public Predmet? UpdatePredmet(Predmet predmet)
        {
            Predmet? stariPredmet = GetPredmetById(predmet.predmetId);
            if (stariPredmet is null) return null;

            stariPredmet.predmetId = predmet.predmetId;
            stariPredmet.sifra = predmet.sifra;
            stariPredmet.naziv = predmet.naziv; 
            stariPredmet.semestar = predmet.semestar;
            stariPredmet.godina_izvodjenja_predmeta = predmet.godina_izvodjenja_predmeta;
            stariPredmet.profesor = predmet.profesor;
            stariPredmet.espb = predmet.espb;
            stariPredmet.polozili = predmet.polozili;
            stariPredmet.nisu_polozili = predmet.nisu_polozili;

            _storage.Save(_predmeti);

            return stariPredmet;
        }

        public Predmet? RemovePredmet(int Id)
        {
            Predmet? predmeti = GetPredmetById(Id);

            if (predmeti is null) return null;
            _predmeti.Remove(predmeti);
            _storage.Save(_predmeti);

            return predmeti;
        }

        public Predmet? GetPredmetById(int id)
        {
            return _predmeti.Find(p => p.predmetId == id);
        }

        public List<Predmet> DobaviSvePredmete()
        {
            return _predmeti;
        }
    }
}
