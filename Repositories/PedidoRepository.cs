using Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class PedidoRepository
{
    private readonly AppDbContext _context = new AppDbContext();

    public void Adicionar(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        _context.SaveChanges();
    }

    public List<Pedido> Listar()
    {
        return _context.Pedidos
            .Include(p => p.Itens)
            .ToList();
    }

    public Pedido BuscarPorId(int id)
    {
        return _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefault(p => p.Id == id);
    }

    public void Atualizar(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        _context.SaveChanges();
    }

    public void Remover(int id)
    {
        var pedido = BuscarPorId(id);
        if (pedido != null)
        {
            _context.Pedidos.Remove(pedido);
            _context.SaveChanges();
        }
    }
}