using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace RobertDulikAplikacjaInzynierska.Services
{
    public class StudentService : IStudentService
    //wzięte z microsoftu a nie AI!
    //https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0&tabs=visual-studio
    {
        private readonly ApplicationDbContext _context; 

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DodajStudenta(Student student)
        {
            Student NowyStudent = student;
            Praca NowaPraca = new Praca
            {
                Student = NowyStudent,
                Tytul = student.TytulPracy,
                IndeksStudenta = student.Indeks,
                // dodac promotora jak zrobimy logowanie
            };


            _context.Studenci.Add(NowyStudent); //tak wyglada dodawanie studenta do bazy danych
            _context.Prace.Add(NowaPraca);

            await _context.SaveChangesAsync(); //oczekiwanie aż freamework zrobi swoje
        }

        public async Task<List<Student>> PobierzStudentow()
        {
            var studenci = await _context.Studenci.ToListAsync(); //pobranie studentów z bazy danych
            return studenci;
        }

        public async Task<Student> PobierzStudenta(string indeks) //jeden student
        {
            return await _context.Studenci.Include(s => s.Praca).FirstAsync(s => s.Indeks == indeks);
        }
    }
}