using Models;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class EstoqueRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Inserir(ItemEstoque item)
        {
            _context.ItemEstoque.Add(item);
            _context.SaveChanges();
        }

        public void Adicionar(ItemEstoque item)
        {
            Inserir(item);
        }

        public void BaixarEstoque(int id, int quantidade)
        {
            var item = _context.ItemEstoque.Find(id);

            if (item != null)
            {
                if (item.Quantidade >= quantidade)
                {
                    item.Quantidade -= quantidade;
                    _context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Estoque insuficiente!");
                }
            }
        }

        public void BaixaEstoque(int id, int quantidade)
        {
            BaixarEstoque(id, quantidade);
        }

        public List<ItemEstoque> Listar()
        {
            return _context.ItemEstoque.ToList();
        }

        public List<ItemEstoque> EstoqueBaixo(int limite)
        {
            return _context.ItemEstoque
                .Where(i => i.Quantidade <= limite)
                .ToList();
        }


        public List<ItemEstoque> ListarEstoqueBaixo(int limite)
        {
            return EstoqueBaixo(limite);
        }
    }
}