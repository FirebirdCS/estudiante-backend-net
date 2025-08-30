using Microsoft.EntityFrameworkCore;
using WebEstudianteApi.Entities;

namespace WebEstudianteApi
{
    public class EstudianteDbContext : DbContext
    {
        public DbSet<Estudiante> Estudiante { get; set; }

        public EstudianteDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudiante>().ToTable("Estudiante").HasKey(e => new { e.EstudianteID });
        }
    }
}
