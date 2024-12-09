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
    public class AdresaDAO
    {
        private readonly List<Adresa> _adrese;
        private readonly Storage<Adresa> _storage;

        public Subject AdresaSubject;

        public AdresaDAO()
        {
            _storage = new Storage<Adresa>("adrese.txt");
            _adrese = _storage.Load();

            AdresaSubject=new Subject();
        }

        private int GenerateId()
        {
            if (_adrese.Count == 0) return 0;
            return _adrese[^1].AdresaId + 1;
        }

        public Adresa AddAdresa(Adresa adresa)
        {
            adresa.AdresaId = GenerateId();
            _adrese.Add(adresa);
            _storage.Save(_adrese);
            AdresaSubject.NotifyObservers();
            return adresa;
        }

        public Adresa? UpdateAdresa(Adresa adresa)
        {
            Adresa? staraAdresa = GetAdresaById(adresa.AdresaId);
            if (staraAdresa is null) return null;

            staraAdresa.AdresaId = adresa.AdresaId;
            staraAdresa.Ulica = adresa.Ulica;
            staraAdresa.Broj = adresa.Broj;
            staraAdresa.Grad = adresa.Grad;
            staraAdresa.Drzava = adresa.Drzava;

            _storage.Save(_adrese);
            AdresaSubject.NotifyObservers();

            return staraAdresa;
        }

        public Adresa? RemoveAdresa(int id)
        {
            Adresa? adresa = GetAdresaById(id);
            if(adresa == null)  return null;

            _adrese.Remove(adresa);
            _storage.Save(_adrese);
            AdresaSubject.NotifyObservers();

            return adresa;
        }

        public Adresa? GetAdresaById(int id)
        {
            return _adrese.Find(a => a.AdresaId == id);
        }

        public List<Adresa> DobaviSveAdrese()
        {
            return _adrese;
        }

        public void Save()
        {
            _storage.Save(_adrese);
        }
    }
}
