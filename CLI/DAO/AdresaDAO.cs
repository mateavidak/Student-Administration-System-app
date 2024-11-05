using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using CLI.Model;
using CLI.Storage;

namespace CLI.DAO
{
    internal class AdresaDAO
    {
        private readonly List<Adresa> _adrese;
        private readonly Storage<Adresa> _storage;

        public AdresaDAO()
        {
            _storage = new Storage<Adresa>("adrese.txt");
            _adrese = _storage.Load();
        }

        private int GenerateId()
        {
            if (_adrese.Count == 0) return 0;
            return _adrese[^1].adresaId + 1;
        }

        public Adresa AddAdresa(Adresa adresa)
        {
            adresa.adresaId = GenerateId();
            _adrese.Add(adresa);
            _storage.Save(_adrese);
            return adresa;
        }

        public Adresa? UpdateAdresa(Adresa adresa)
        {
            Adresa? staraAdresa = GetAdresaById(adresa.adresaId);
            if (staraAdresa is null) return null;

            staraAdresa.adresaId = adresa.adresaId;
            staraAdresa.ulica = adresa.ulica;
            staraAdresa.broj = adresa.broj;
            staraAdresa.grad = adresa.grad;
            staraAdresa.drzava = adresa.drzava;

            _storage.Save(_adrese);

            return staraAdresa;
        }

        public Adresa? RemoveAdresa(int id)
        {
            Adresa? adresa = GetAdresaById(id);
            if(adresa == null)  return null;

            _adrese.Remove(adresa);
            _storage.Save(_adrese);

            return adresa;
        }

        private Adresa? GetAdresaById(int id)
        {
            return _adrese.Find(a => a.adresaId == id);
        }

        public List<Adresa> DobaviSveAdrese()
        {
            return _adrese;
        }

        public List<Adresa> DobaviSveAdrese(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Adresa> adrese = _adrese;

            switch (sortCriteria)
            {
                case "AdresaId":
                    adrese = _adrese.OrderBy(x => x.adresaId);
                    break;

            }

            if (sortDirection == SortDirection.Descending)
            {
                adrese = adrese.Reverse();
            }

            adrese = adrese.Skip((page - 1) * pageSize).Take(pageSize);

            return adrese.ToList();
        }

    }
}
