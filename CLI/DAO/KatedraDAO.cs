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
            return _katedre[^1].KatedraId + 1;
        }

        public Katedra AddKatedra(Katedra katedra)
        {
            katedra.KatedraId = GenerateId();
            _katedre.Add(katedra);
            _storage.Save(_katedre);
            return katedra;
        }

        public Katedra? UpdateKatedra(Katedra katedra)
        {
            Katedra? oldKatedra = GetKatedraById(katedra.KatedraId);
            if (oldKatedra is null) return null;

            oldKatedra.KatedraId = katedra.KatedraId;
            oldKatedra.NazivKatedre = katedra.NazivKatedre;
            oldKatedra.SpisakProfesora = katedra.SpisakProfesora;
            oldKatedra.SefKatedre = katedra.SefKatedre;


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
            return _katedre.Find(k => k.KatedraId == id);
        }

        public List<Katedra> GetAllKatedra()
        {
            return _katedre;
        }


        public void Save()
        {
            _storage.Save(_katedre);
        }

    }
}
