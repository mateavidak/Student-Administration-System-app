using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Storage;


namespace CLI.DAO
{
    public class ProfesorDAO
    {

        private readonly List<Profesor> _profesori;
        private readonly Storage<Profesor> _storage;

        public ProfesorDAO()
        {
            _storage = new Storage<Profesor>("profesori.txt");
            _profesori = _storage.Load();
        }

        private int GenerateId()
        {
            if (_profesori.Count == 0) return 0;
            return _profesori[^1].profId + 1;
        }

        public Profesor AddProfesor(Profesor profesor)
        {
            profesor.profId = GenerateId();
            _profesori.Add(profesor);
            _storage.Save(_profesori);
            return profesor;
        }

        public Profesor? UpdateProfesor(Profesor profesor)
        {
            Profesor? stariProfesor = GetProfesorById(profesor.profId);
            if (stariProfesor is null) return null;

            stariProfesor.profId = profesor.profId;
            stariProfesor.prezime = profesor.prezime;
            stariProfesor.ime = profesor.ime;
            stariProfesor.datum_rodjenja = profesor.datum_rodjenja;
            stariProfesor.adresa = profesor.adresa;
            stariProfesor.telefon = profesor.telefon;
            stariProfesor.email = profesor.email;
            stariProfesor.broj_licne_karte = profesor.broj_licne_karte;
            stariProfesor.zvanje = profesor.zvanje;
            stariProfesor.godine_staza = profesor.godine_staza;
            stariProfesor.predmeti_predaje = profesor.predmeti_predaje;

            _storage.Save(_profesori);
            return stariProfesor;
        }

        public Profesor? RemoveProfesor(int id)
        {
            Profesor? profesor = GetProfesorById(id);
            if (profesor == null) return null;

            _profesori.Remove(profesor);
            _storage.Save(_profesori);
            return profesor;
        }

        private Profesor? GetProfesorById(int id)
        {
            return _profesori.Find(p => p.profId == id);
        }

        public List<Profesor> DobaviSveProfesore()
        {
            return _profesori;
        }

        public List<Profesor> DobaviSveProfesore(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Profesor> profesori = _profesori;

            
            switch (sortCriteria)
            {
                case "ProfId":
                    profesori = _profesori.OrderBy(x => x.profId);
                    break;
                case "Ime":
                    profesori = _profesori.OrderBy(x => x.ime);
                    break;
                case "Prezime":
                    profesori = _profesori.OrderBy(x => x.prezime);
                    break;
                case "Godine staza":
                    profesori = _profesori.OrderBy(x => x.godine_staza);
                    break;
            }

            
            if (sortDirection == SortDirection.Descending)
                profesori = profesori.Reverse();

            profesori = profesori.Skip((page - 1) * pageSize).Take(pageSize);

            return profesori.ToList();
        }
    }
}

