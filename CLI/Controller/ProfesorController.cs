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
    public class ProfesorController
    {
        private readonly ProfesorDAO _profesori;

        public ProfesorController()
        {
            _profesori = new ProfesorDAO();
        }

        public List<Profesor> GetAllProfesori()
        {
            return _profesori.DobaviSveProfesore();
        }

        public void Add(Profesor profesor)
        {
            _profesori.AddProfesor(profesor);
        }

        public void Update(Profesor profesor)
        {
            _profesori.UpdateProfesor(profesor);
        }
        public void Delete(int profId)
        {
            _profesori.RemoveProfesor(profId);
        }

        public void Subscribe(IObserver observer)
        {
            {
                _profesori.ProfesorSubject.Subscribe(observer);
            }
        }

        public Profesor? GetProfesorById(int profesorId)
        {
            return _profesori.GetProfesorById(profesorId);
        }
        public void Save()
        {
            _profesori.Save();
        }


        public List<Profesor> GetProfesorByText(string searchText)
        {
            var profesori = _profesori.DobaviSveProfesore(); 

            var filteredProfesori = profesori.Where(p =>
                p.Ime.ToLower().Contains(searchText.ToLower()) ||
                p.Prezime.ToLower().Contains(searchText.ToLower()) ||
                p.Zvanje.ToLower().Contains(searchText.ToLower()) ||
                p.Email.ToLower().Contains(searchText.ToLower()) 
            ).ToList();

            return filteredProfesori;
        }
    }
}
