using Models;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class CursoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void InserirVarios()
        {
            var cursos = new List<Curso>
            {
                new Curso { Nome = "C#", CargaHoraria = 40 },
                new Curso { Nome = "Java", CargaHoraria = 60 },
                new Curso { Nome = "Python", CargaHoraria = 30 },
                new Curso { Nome = "Banco de Dados", CargaHoraria = 50 },
                new Curso { Nome = "Web", CargaHoraria = 20 }
            };

            _context.Cursos.AddRange(cursos);
            _context.SaveChanges();
        }

        public void Adicionar(Curso curso)
        {
            _context.Cursos.Add(curso);
            _context.SaveChanges();
        }

        public List<Curso> Listar()
        {
            return _context.Cursos.ToList();
        }

        public List<Curso> FiltrarPorCarga(int cargaMinima)
        {
            return _context.Cursos
                .Where(c => c.CargaHoraria >= cargaMinima)
                .ToList();
        }


        public List<Curso> FiltrarPorCargaHoraria(int cargaMinima)
        {
            return FiltrarPorCarga(cargaMinima);
        }

        public List<Curso> OrdenarPorNome()
        {
            return _context.Cursos
                .OrderBy(c => c.Nome)
                .ToList();
        }
    }
}