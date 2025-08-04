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
    public class ProfesorDAO
    {

        private readonly List<Profesor> _profesori;
        private readonly Storage<Profesor> _storage;

        public Subject ProfesorSubject;

        public ProfesorDAO()
        {
            _storage = new Storage<Profesor>("profesori.txt");
            _profesori = _storage.Load();
            ProfesorSubject = new Subject();
            /*
            foreach (Profesor profesor in DobaviSveProfesore())
            {
                profesor.Adresa.AdresaId = AdresaDAO.GetAdresaById(profesor.Adresa.AdresaId);
            }*/
        }

        private int GenerateId()
        {
            if (_profesori.Count == 0) return 0;
            return _profesori[^1].ProfId + 1;
        }

        public Profesor AddProfesor(Profesor profesor)
        {
            profesor.ProfId = GenerateId();
            AdresaDAO adresaDAO = new AdresaDAO();
            profesor.Adresa.AdresaId = adresaDAO.GenerateId() - 1;

            _profesori.Add(profesor);
            _storage.Save(_profesori);
            ProfesorSubject.NotifyObservers();
            return profesor;
        }

        public Profesor? UpdateProfesor(Profesor profesor)
        {
            Profesor? stariProfesor = GetProfesorById(profesor.ProfId);
            if (stariProfesor is null) return null;

            stariProfesor.ProfId = profesor.ProfId;
            stariProfesor.Prezime = profesor.Prezime;
            stariProfesor.Ime = profesor.Ime;
            stariProfesor.DatumRodjenja = profesor.DatumRodjenja;
            stariProfesor.Adresa = profesor.Adresa;
            stariProfesor.Telefon = profesor.Telefon;
            stariProfesor.Email = profesor.Email;
            stariProfesor.BrojLicneKarte = profesor.BrojLicneKarte;
            stariProfesor.Zvanje = profesor.Zvanje;
            stariProfesor.GodineStaza = profesor.GodineStaza;
            stariProfesor.PredmetiPredaje = profesor.PredmetiPredaje;
            stariProfesor.KatedraId = profesor.KatedraId;

            _storage.Save(_profesori);
            ProfesorSubject.NotifyObservers();

            return stariProfesor;
        }

        public Profesor? RemoveProfesor(int id)
        {
            Profesor? profesor = GetProfesorById(id);
            if (profesor == null) return null;

            if (profesor.Adresa != null)
            {
                AdresaDAO adresaDAO = new AdresaDAO();

                bool isShared = _profesori.Any(s => s.Adresa?.AdresaId == profesor.Adresa.AdresaId && s.ProfId != profesor.ProfId);

                if (!isShared)
                {
                    adresaDAO.RemoveAdresa(profesor.Adresa.AdresaId);
                }
            }
            PredmetDAO predmetDAO = new PredmetDAO();
            var sviPredmeti = predmetDAO.DobaviSvePredmete();

            foreach (var predmet in sviPredmeti)
            {
                if (predmet.Profesor != null && predmet.Profesor.ProfId == profesor.ProfId)
                {
                    predmet.Profesor = new Profesor() { ProfId = -1 };
                    predmetDAO.UpdatePredmet(predmet);
                }
            }
            _profesori.Remove(profesor);
            _storage.Save(_profesori);
            ProfesorSubject.NotifyObservers();

            return profesor;
        }

        public Profesor? GetProfesorById(int id)
        {
            return _profesori.Find(p => p.ProfId == id);
        }

        public List<Profesor> DobaviSveProfesore()
        {
            return _profesori;
        }

        public void Save()
        {
            _storage.Save(_profesori);
        }
    }
}

