using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CLI.Model;
using CLI.Storage;

namespace CLI.DAO
{
    public class IndeksDAO
    {

        private readonly List<Indeks> _indeksi;
        private readonly Storage<Indeks> _storage;

        public IndeksDAO()
        {
            _storage = new Storage<Indeks>("indeksi.txt");
            _indeksi = _storage.Load();
        }

        private int GenerateId()
        {
            if (_indeksi.Count == 0) return 0;
            return _indeksi[^1].indeksId + 1;
        }
        
        public Indeks AddIndeks(Indeks indeks)
        {
            indeks.indeksId = GenerateId();
            _indeksi.Add(indeks);
            _storage.Save(_indeksi);
            return indeks;
        }

        public Indeks? UpdateIndeks(Indeks indeks)
        {
            Indeks? stariIndeks = GetIndeksById(indeks.indeksId);
            if(stariIndeks is null) return null;

            stariIndeks.indeksId = indeks.indeksId;
            stariIndeks.oznakaSmjera = indeks.oznakaSmjera;
            stariIndeks.brojUpisa = indeks.brojUpisa;
            stariIndeks.godinaUpisa = indeks.godinaUpisa;

            _storage.Save(_indeksi);

            return stariIndeks; 
        }

        public Indeks? RemoveIndeks(int id)
        {
            Indeks? indeks = GetIndeksById(id);
            if (indeks == null) return null;

            _indeksi.Remove(indeks);
            _storage.Save(_indeksi);

            return indeks;
        }

        private Indeks? GetIndeksById(int id)
        {
            return _indeksi.Find(i => i.indeksId == id);
        }

        public List<Indeks> DobaviSveIndekse()
        {
            return _indeksi;
        }

        public List<Indeks> DobaviSveIndekse(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Indeks> indeksi = _indeksi;

            switch(sortCriteria)
            {
                case "Indeks id":
                    indeksi = _indeksi.OrderBy(x => x.indeksId);
                break;
            }

            if(sortDirection == SortDirection.Descending)
            {
                indeksi = indeksi.Reverse();
            }

            indeksi = indeksi.Skip((page - 1) * pageSize).Take(pageSize);

            return indeksi.ToList();
        }

    }
}
