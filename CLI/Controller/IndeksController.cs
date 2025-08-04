using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Observer;
using CLI.DAO;
using CLI.Model;

namespace CLI.Controller
{
    public class IndeksController
    {
        private readonly IndeksDAO _index;

        public IndeksController()
        {

            _index = new IndeksDAO();

        }
        public List<Indeks> GetAllIndexes()
        {
            return _index.DobaviSveIndekse();
        }

        public void Add(Indeks index)
        {
            _index.AddIndeks(index);
        }
        public void Update(Indeks index)
        {
            _index.UpdateIndeks(index);
        }
        public void Delete(int addressid)
        {
            _index.RemoveIndeks(addressid);
        }
        public void Subscribe(IObserver observer)
        {
            _index.IndeksSubject.Subscribe(observer);
        }

        public Indeks? getIndexById(int index)
        {
            return _index.GetIndeksById(index); 

        }
    }
}
