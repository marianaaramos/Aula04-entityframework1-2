using Models;
using System.Collections.Generic;
using System.Linq;

public class ProfessorRepository
{
    private readonly AppDbContext _context = new AppDbContext();

    public void Adicionar(Professor professor)
    {
        _context.Professores.Add(professor);
        _context.SaveChanges();
    }

    public List<Professor> Listar()
    {
        return _context.Professores.ToList();
    }

    public Professor BuscarPorId(int id)
    {
        return _context.Professores.FirstOrDefault(p => p.Id == id);
    }

    public void Atualizar(Professor professor)
    {
        _context.Professores.Update(professor);
        _context.SaveChanges();
    }

    public void Remover(int id)
    {
        var professor = BuscarPorId(id);
        if (professor != null)
        {
            _context.Professores.Remove(professor);
            _context.SaveChanges();
        }
    }
}