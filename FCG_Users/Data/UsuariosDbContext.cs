using FCG_Users.Models;
using Microsoft.EntityFrameworkCore;
using FCG_Users.Configurations;

namespace FCG_Users.Data
{
    public class UsuariosDbContext : DbContext
    {
        public UsuariosDbContext(DbContextOptions<UsuariosDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuariosConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
