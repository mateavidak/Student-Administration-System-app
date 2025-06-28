using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLI.Serialization;

namespace CLI.Model
{
    public class StudentPredmet : ISerializable
    {

        public int Id { get; set; }
        public int IdStudenta { get; set; }
        public int IdPredmeta { get; set; }

        public StudentPredmet(int id, int idstudenta, int idpredmeta)
        {
            this.Id = id;
            this.IdStudenta = idstudenta;
            this.IdPredmeta = idpredmeta;
        }

        public StudentPredmet() { }



        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                IdStudenta.ToString(),
                IdPredmeta.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            IdStudenta = int.Parse(values[1]);
            IdPredmeta = int.Parse(values[2]);
        }
    }
}
