using Microsoft.EntityFrameworkCore;
using Crud.Models;

namespace Crud.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<LivroModel> Livros { get; set; }
}