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
    public class IndeksDAO
    {

        private readonly List<Indeks> _indeksi;
        private readonly Storage<Indeks> _storage;


        public Subject IndeksSubject;

        public IndeksDAO()
        {
            _storage = new Storage<Indeks>("indeksi.txt");
            _indeksi = _storage.Load();

            IndeksSubject = new Subject();
        }

        private int GenerateId()
        {
            if (_indeksi.Count == 0) return 0;
            return _indeksi[^1].IndeksId + 1;
        }
        
        public Indeks AddIndeks(Indeks indeks)
        {
            indeks.IndeksId = GenerateId();
            _indeksi.Add(indeks);
            _storage.Save(_indeksi);
            IndeksSubject.NotifyObservers();
            return indeks;
        }

        public Indeks? UpdateIndeks(Indeks indeks)
        {
            Indeks? stariIndeks = GetIndeksById(indeks.IndeksId);
            if(stariIndeks is null) return null;

            stariIndeks.IndeksId = indeks.IndeksId;
            stariIndeks.OznakaSmjera = indeks.OznakaSmjera;
            stariIndeks.BrojUpisa = indeks.BrojUpisa;
            stariIndeks.GodinaUpisa = indeks.GodinaUpisa;

            _storage.Save(_indeksi);
            IndeksSubject.NotifyObservers();


            return stariIndeks; 
        }

        public Indeks? RemoveIndeks(int id)
        {
            Indeks? indeks = GetIndeksById(id);
            if (indeks == null) return null;

            _indeksi.Remove(indeks);
            _storage.Save(_indeksi);
            IndeksSubject.NotifyObservers();


            return indeks;
        }

        public Indeks? GetIndeksById(int id)
        {
            return _indeksi.Find(i => i.IndeksId == id);
        }

        public List<Indeks> DobaviSveIndekse()
        {
            return _indeksi;
        }

    }
}
