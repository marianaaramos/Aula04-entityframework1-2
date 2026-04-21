using System;
using Models;
using Repositories;

namespace Framew1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EX. 1 PRODUTOS \n");

            var repo = new ProdutosRepository();
            var clienteRepo = new ClienteRepository();
            var cursoRepo = new CursoRepository();
            var estoqueRepo = new EstoqueRepository();

            Console.WriteLine("NOVOS PRODUTOS: \n");

            using (var context = new AppDbContext())
{
    context.Database.EnsureCreated();
}

            var novoProduto = new Produtos
            {
                Nome = "Mouse",
                Preco = 50.0
            };

            var novoProduto1 = new Produtos
            {
                Nome = "Teclado",
                Preco = 100.0
            };

            var novoProduto2 = new Produtos
            {
                Nome = "Mousepad",
                Preco = 40.0
            };

            repo.Adicionar(novoProduto);
            repo.Adicionar(novoProduto1);
            repo.Adicionar(novoProduto2);

            Console.WriteLine("Produtos adicionados com sucesso! \n");

            Console.WriteLine("LISTANDO PRODUTOS: \n");

            var lista = repo.Listar();

            foreach (var e in lista)
            {
                Console.WriteLine($"{e.Id} - {e.Nome} - {e.Preco}");
            }

            Console.WriteLine();

            Console.WriteLine("PRODUTOS ACIMA DE 50:\n");

            var listaFiltrada = repo.ListarAcimaDoPreco(50);

            foreach (var p in listaFiltrada)
            {
                Console.WriteLine($"{p.Id} - {p.Nome} - {p.Preco}");
            }
//---------------------------------------------------------------------------
            Console.WriteLine("EX. 2 CLIENTES \n");

            var c1 = new Cliente { Nome = "Ana", Email = "ana@email.com" };
            var c2 = new Cliente { Nome = "Bruno", Email = "emailinvalido" };
            var c3 = new Cliente { Nome = "Carlos", Email = "carlos@email.com" };

            clienteRepo.Adicionar(c1);
            clienteRepo.Adicionar(c2);
            clienteRepo.Adicionar(c3);

            Console.WriteLine("Clientes cadastrados! \n");

            var clientes = clienteRepo.Listar();

            foreach (var c in clientes)
                Console.WriteLine($"{c.Id} - {c.Nome} - {c.Email}");

            Console.WriteLine("Buscar por email: \n");

            var encontrado = clienteRepo.BuscarPorEmail("ana@email.com");

            if (encontrado != null)
                Console.WriteLine($"{encontrado.Nome} - {encontrado.Email}");

//---------------------------------------------------------------------------
            Console.WriteLine("EX. 3 CURSOS\n");

            cursoRepo.Adicionar(new Curso { Nome = "Python", CargaHoraria = 40 });
            cursoRepo.Adicionar(new Curso { Nome = "Java", CargaHoraria = 60 });
            cursoRepo.Adicionar(new Curso { Nome = "C#", CargaHoraria = 80 });
            cursoRepo.Adicionar(new Curso { Nome = "HTML", CargaHoraria = 20 });
            cursoRepo.Adicionar(new Curso { Nome = "SQL", CargaHoraria = 30 });

            Console.WriteLine("Cursos cadastrados! \n");

            var cursos = cursoRepo.Listar();

            foreach (var c in cursos)
                Console.WriteLine($"{c.Id} - {c.Nome} - {c.CargaHoraria}h");

            Console.WriteLine("Cursos com carga >= 40: \n");

            var cursosFiltrados = cursoRepo.FiltrarPorCargaHoraria(40);

            foreach (var c in cursosFiltrados)
                Console.WriteLine($"{c.Nome} - {c.CargaHoraria}h");

//---------------------------------------------------------------------------
            Console.WriteLine("EX. 4 ITEM E ESTOQUE");

            estoqueRepo.Adicionar(new ItemEstoque { Nome = "Caneta", Quantidade = 50 });
            estoqueRepo.Adicionar(new ItemEstoque { Nome = "Caderno", Quantidade = 3 });
            estoqueRepo.Adicionar(new ItemEstoque { Nome = "Borracha", Quantidade = 10 });

            estoqueRepo.BaixaEstoque(1, 47);
            estoqueRepo.BaixaEstoque(2, 10);

            Console.WriteLine("Itens cadastrados!\n");

            var itens = estoqueRepo.Listar();

            foreach (var i in itens)
                Console.WriteLine($"{i.Id} - {i.Nome} - {i.Quantidade}");

            Console.WriteLine("Estoque baixo:n/");

            var baixos = estoqueRepo.ListarEstoqueBaixo(5);

            foreach (var i in baixos)
                Console.WriteLine($"{i.Nome} - {i.Quantidade}");


//---------------------------------------------------------------------------
            Console.WriteLine("EX. 5 PEDIDOS\n");

            var pedido = new Pedido
            {
                Data = DateTime.Now,
                Itens = new List<ItemPedido>
                {
                    new ItemPedido { Produto = "Notebook", Quantidade = 1 },
                    new ItemPedido { Produto = "Mouse", Quantidade = 2 }
                }
            };

            Console.WriteLine($"Pedido criado em {pedido.Data}");

            int total = 0;

            foreach (var item in pedido.Itens)
            {
                Console.WriteLine($"{item.Produto} - {item.Quantidade}");
                total += item.Quantidade;
            }

            Console.WriteLine($"\nTotal de itens: {total}");

            Console.WriteLine("Fim da exceução!");
        }
    }
}
    
