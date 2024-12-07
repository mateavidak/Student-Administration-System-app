using CLI.DAO;
using CLI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI.Controller
{
    public class OceneNaIspituController
    {
        private readonly OcenaNaIspituDAO _ocjene;

        public OceneNaIspituController()
        {
            _ocjene = new OcenaNaIspituDAO();
        }

        public List<OcenaNaIspitu> GetAllOcjenaNaIspitu()
        {
            return _ocjene.GetAllOcjenaNaIspitu();
        }

        public void Add(OcenaNaIspitu ocjena)
        {
            _ocjene.AddOcjena(ocjena);
        }

        public void Delete(int ocjenaId)
        {
            _ocjene.RemoveOcjena(ocjenaId);
        }

        public void Update(OcenaNaIspitu ocjena)
        {
            _ocjene.UpdateOcjena(ocjena);
        }
    }
}
