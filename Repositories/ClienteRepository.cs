using System.Text.RegularExpressions;
using Models;

namespace Repositories{

public class ClienteRepository
{
    private readonly AppDbContext _context = new AppDbContext();

    public bool EmailValido(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    public void Adicionar(Cliente c)
    {
        if (!EmailValido(c.Email))
        {
            Console.WriteLine("Email inválido!");
            return;
        }

        _context.Clientes.Add(c);
        _context.SaveChanges();
    }

    public List<Cliente> Listar()
    {
        return _context.Clientes.ToList();
    }

    public Cliente BuscarPorId(int id)
    {
        return _context.Clientes.FirstOrDefault(c => c.Id == id);
    }

    public Cliente BuscarPorEmail(string email)
    {
        return _context.Clientes.FirstOrDefault(c => c.Email == email);
    }

    public void Atualizar(Cliente cliente)
    {
        var existente = _context.Clientes.Find(cliente.Id);

        if (existente != null)
        {
            existente.Nome = cliente.Nome;
            existente.Email = cliente.Email;
            _context.SaveChanges();
        }
    }

    public void Remover(int id)
    {
        var cliente = _context.Clientes.Find(id);

        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
        }
    }
}
}