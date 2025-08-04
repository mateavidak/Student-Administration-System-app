using CLI.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using CLI.Observer;
using System.Net;

namespace CLI.Controller
{
    public class AdresaController
    {

        private readonly AdresaDAO _adrese;

        public AdresaController()
        {
            _adrese = new AdresaDAO();
        }

        public List<Adresa> GetAllAdrese()
        {
            return _adrese.DobaviSveAdrese();
        }

        public void Add(Adresa adresa)
        {
            _adrese.AddAdresa(adresa);
        }

        public void Delete(int adresaId)
        {
            _adrese.RemoveAdresa(adresaId);
        }

        public void Update(Adresa adresa)
        {
            _adrese.UpdateAdresa(adresa);
        }

        public void Subscribe(IObserver observer)
        {
            {
                _adrese.AdresaSubject.Subscribe(observer);
            }
        }


        public Adresa? getAddressById(int addressid)
        {
            return _adrese.GetAdresaById(addressid);

        }

        public void Save()
        {
            _adrese.Save();
        }


    }
}

