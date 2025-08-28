using Microsoft.EntityFrameworkCore;
using api1.Models;

namespace api1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Referencia a la tabla usuarios
        public DbSet<Usuario> usuarios { get; set; }

        // Referencia a la tabla post
        public DbSet<Post> post { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Post>()
                .HasOne(p => p.usuario)
                .WithMany(u => u.posts)
                .HasForeignKey(p => p.idUsuario);

            modelBuilder.Entity<Post>()
                .Property(p => p.idUsuario)
                .HasColumnName("id_usuario");
        }

        
        
    }
}