using Microsoft.EntityFrameworkCore;
using CrudApi.Models;

namespace CrudApi.Data{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> context) : base(context)
        {
            
        }

        public DbSet<InfoPessoa> InfoPessoas { get; set; }
    }
}