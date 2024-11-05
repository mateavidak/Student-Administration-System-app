using CLI.Model;
using CLI.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CLI.DAO
{
    public class KatedraDAO
    {
        private readonly List<Katedra> _katedre;
        private readonly Storage<Katedra> _storage;


        public KatedraDAO()
        {
            _storage = new Storage<Katedra>("katedre.txt");
            _katedre = _storage.Load();
        }

        private int GenerateId()
        {
            if (_katedre.Count == 0) return 0;
            return _katedre[^1].katedraId + 1;
        }

        public Katedra AddKatedra(Katedra katedra)
        {
            katedra.katedraId = GenerateId();
            _katedre.Add(katedra);
            _storage.Save(_katedre);
            return katedra;
        }

        public Katedra? UpdateKatedra(Katedra katedra)
        {
            Katedra? oldKatedra = GetKatedraById(katedra.katedraId);
            if (oldKatedra is null) return null;

            oldKatedra.katedraId = katedra.katedraId;
            oldKatedra.nazivKatedre = katedra.nazivKatedre;
            oldKatedra.spisakProfesora = katedra.spisakProfesora;
            oldKatedra.sefKatedre = katedra.sefKatedre;


            _storage.Save(_katedre);
            return oldKatedra;
        }

        public Katedra? RemoveKatedra(int id)
        {
            Katedra? katedra = GetKatedraById(id);
            if (katedra == null) return null;

            _katedre.Remove(katedra);
            _storage.Save(_katedre);
            return katedra;
        }

        private Katedra? GetKatedraById(int id)
        {
            return _katedre.Find(k => k.katedraId == id);
        }

        public List<Katedra> GetAllVehicles()
        {
            return _katedre;
        }

        public List<Katedra> GetAllKatedra(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Katedra> katedra = _katedre;

            // sortiraj vehicles ukoliko je sortCriteria naveden
            switch (sortCriteria)
            {
                case "Id":
                    katedra = _katedre.OrderBy(x => x.katedraId);
                    break;
                case "Sef":
                    katedra = _katedre.OrderBy(x => x.sefKatedre);
                    break;
                
            }

            if (sortDirection == SortDirection.Descending)
                    katedra = katedra.Reverse();

           
            katedra = katedra.Skip((page - 1) * pageSize).Take(pageSize);

            return katedra.ToList();
        }
    }
}
