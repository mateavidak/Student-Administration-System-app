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
    public class OcenaNaIspituDAO
    {
        private readonly List<OcenaNaIspitu> _ocjene;
        private readonly Storage<OcenaNaIspitu> _storage;


        public OcenaNaIspituDAO()
        {
            _storage = new Storage<OcenaNaIspitu>("ocene.txt");
            _ocjene = _storage.Load();
        }

        private int GenerateId()
        {
            if (_ocjene.Count == 0) return 0;
            return _ocjene[^1].ocjenaId + 1;
        }

        public OcenaNaIspitu AddOcjena(OcenaNaIspitu ocjena)
        {
            ocjena.ocjenaId = GenerateId();
            _ocjene.Add(ocjena);
            _storage.Save(_ocjene);
            return ocjena;
        }

        public OcenaNaIspitu? UpdateOcjena(OcenaNaIspitu ocjena)
        {
            OcenaNaIspitu? oldOcjena = GetOcjenaById(ocjena.ocjenaId);
            if (oldOcjena is null) return null;

            oldOcjena.ocjenaId = ocjena.ocjenaId;
            oldOcjena.studentKojiJePolozioIspit = ocjena.studentKojiJePolozioIspit;
            oldOcjena.predmet = ocjena.predmet;
            oldOcjena.brojcanaVrijednostOcjene = ocjena.brojcanaVrijednostOcjene;
            _storage.Save(_ocjene);
            return oldOcjena;
        }

        public OcenaNaIspitu? RemoveOcjena(int id)
        {
            OcenaNaIspitu? ocjena = GetOcjenaById(id);
            if (ocjena == null) return null;

            _ocjene.Remove(ocjena);
            _storage.Save(_ocjene);
            return ocjena;
        }

        private OcenaNaIspitu? GetOcjenaById(int id)
        {
            return _ocjene.Find(o => o.ocjenaId == id);
        }

        public List<OcenaNaIspitu> GetAllOcjenaNaIspitu()
        {
            return _ocjene;
        }

        public List<OcenaNaIspitu> GetAllOcjena(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<OcenaNaIspitu> ocjena = _ocjene;

            
            switch (sortCriteria)
            {
                case "Id":
                    ocjena = _ocjene.OrderBy(x => x.ocjenaId);
                    break;
                
            }

            // promeni redosled ukoliko ima potrebe za tim
            if (sortDirection == SortDirection.Descending)
                ocjena = ocjena.Reverse();

            // paginacija
            ocjena = ocjena.Skip((page - 1) * pageSize).Take(pageSize);

            return ocjena.ToList();
        }
    }
}
