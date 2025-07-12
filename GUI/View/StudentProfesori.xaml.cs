using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CLI.Controller;
using CLI.Model;
using GUI.DTO;

namespace GUI.View
{
    public partial class StudentProfesori : Window
    {

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public ObservableCollection<ProfesorPredmetDTO> ProfesorPredmeti { get; set; }

        private ICollectionView profesoriView;

        private StudentDTO student;
        private PredmetController predmetController;
        private ProfesorController profesorController;
        private StudentPredmetController studentPredmetController;

        public StudentProfesori(StudentDTO student,
                                 PredmetController predmetController,
                                 ProfesorController profesorController,
                                 StudentPredmetController studentPredmetController)
        {
            InitializeComponent();
            DataContext = this;
            app = (App)Application.Current;

            this.student = student;
            this.predmetController = predmetController;
            this.profesorController = profesorController;
            this.studentPredmetController = studentPredmetController;

            ProfesorPredmeti = new ObservableCollection<ProfesorPredmetDTO>();
            UcitajProfesoreIPredmeteZaStudenta();
        }

        private void UcitajProfesoreIPredmeteZaStudenta()
        {
            ProfesorPredmeti.Clear();

            var sviPredmeti = predmetController.DobaviSvePredmete();
            var sviProfesori = profesorController.GetAllProfesori();
            var veze = studentPredmetController.DobaviSveStudentPredmete();

            var predmetiStudenta = veze
                .Where(v => v.IdStudenta == student.Id)
                .Select(v => v.IdPredmeta)
                .Distinct()
                .ToList();

            foreach (var predmetId in predmetiStudenta)
            {
                var predmet = sviPredmeti.FirstOrDefault(p => p.PredmetId == predmetId);
                if (predmet != null && predmet.Profesor != null)
                {
                    var profesor = sviProfesori.FirstOrDefault(p => p.ProfId == predmet.Profesor.ProfId);
                    if (profesor != null)
                    {
                        var dto = new ProfesorPredmetDTO
                        {
                            Ime = profesor.Ime,
                            Prezime = profesor.Prezime,
                            Email = profesor.Email,
                            NazivPredmeta = predmet.Naziv,
                            Zvanje = profesor.Zvanje
                        };
                        ProfesorPredmeti.Add(dto);
                    }
                }
            }

          
            profesoriView = CollectionViewSource.GetDefaultView(ProfesorPredmeti);
            ProfesoriDataGrid.ItemsSource = profesoriView;
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            string filter = txtPretraga.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(filter))
            {
                profesoriView.Filter = null;
            }
            else
            {
                
                string[] parts = filter.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

                profesoriView.Filter = obj =>
                {
                    if (obj is ProfesorPredmetDTO dto)
                    {
                        string ime = dto.Ime.ToLower();
                        string prezime = dto.Prezime.ToLower();

                        if (parts.Length == 1)
                        {
                            
                            return prezime.Contains(parts[0]);
                        }
                        else if (parts.Length >= 2)
                        {
                          
                            return prezime.Contains(parts[0]) && ime.Contains(parts[1]);
                        }
                    }
                    return false;
                };
            }

            profesoriView.Refresh();
        }


    }

    public class ProfesorPredmetDTO
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string Zvanje { get; set; }
        public string NazivPredmeta { get; set; }
    }
}
