using System.Collections.Generic;
using System.Linq;
using Models;

namespace Repositories
{
    public class ProdutosRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(Produtos p)
        {
            _context.Produtos.Add(p);
            _context.SaveChanges();
        }

        public List<Produtos> Listar()
        {
            return _context.Produtos.ToList();
        }

        public Produtos BuscarPorId(int id)
        {
            return _context.Produtos.FirstOrDefault(e => e.Id == id);
        }

        public void Atualizar(Produtos produtos)
        {
            var existente = _context.Produtos.Find(produtos.Id);

            if (existente != null)
            {
                existente.Nome = produtos.Nome;
                existente.Preco = produtos.Preco;
                _context.SaveChanges();
            }
        }

        public void Remover(int id)
        {
            var produto = _context.Produtos.Find(id);

            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }
        }

        public List<Produtos> ListarAcimaDoPreco(double valorMinimo)
        {
            return _context.Produtos
                .Where(p => p.Preco > valorMinimo)
                .ToList();
        }
    }
}