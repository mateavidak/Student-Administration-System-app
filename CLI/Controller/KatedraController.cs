using CLI.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Model;
using CLI.Observer;

namespace CLI.Controller
{
    public class KatedraController
    {

        private readonly KatedraDAO _katedre;

        public KatedraController()
        {
            _katedre = new KatedraDAO();
        }

        public List<Katedra> GetAllKatedra()
        {
            return _katedre.GetAllKatedra();
        }

        public void Add(Katedra katedra)
        {
            _katedre.AddKatedra(katedra);
        }

        public void Delete(int katedraId)
        {
            _katedre.RemoveKatedra(katedraId);
        }

        public void Update(Katedra katedra)
        {
            _katedre.UpdateKatedra(katedra);
        }

        public void Save()
        {
            _katedre.Save();
        }


    }
}
