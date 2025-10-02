// Data/AppDbContext.cs
using AutomovilAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomovilAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Automovil> Automoviles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Automovil>()
                .HasIndex(a => a.NumeroMotor)
                .IsUnique();

            modelBuilder.Entity<Automovil>()
                .HasIndex(a => a.NumeroChasis)
                .IsUnique();

            modelBuilder.Entity<Automovil>()
                .Property(a => a.Id)
                .ValueGeneratedOnAdd();
        }
    }
}
