using Microsoft.EntityFrameworkCore;
using Models;
public class AppDbContext : DbContext
{
    public DbSet<Produtos> Produtos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemEstoque> ItemEstoque { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
{
    var connectionString = "server=localhost;database=produtos;user=system_produtos;password=123;";

    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    );
    }
}