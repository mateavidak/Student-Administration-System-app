using CLI.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.DAO;
using CLI.Model;
namespace CLI.Controller
{
    public class PredmetController
    {
        private readonly PredmetDAO _predmeti;

        public PredmetController()
        {
            _predmeti = new PredmetDAO();
        }

        public List<Predmet> DobaviSvePredmete()
        {
            return _predmeti.DobaviSvePredmete();
        }

        public void Add(Predmet predmet)
        {
            _predmeti.AddPredmet(predmet);
        }

        public void Update(Predmet predmet)
        {
            _predmeti.UpdatePredmet(predmet);
        }
        public void Delete(int predmetId)
        {
            _predmeti.RemovePredmet(predmetId);
        }

        public void Subscribe(IObserver observer)
        {
            {
                _predmeti.PredmetSubject.Subscribe(observer);
            }
        }


        public void Save()
        {
            _predmeti.Save();
        }
    }
}
