using CCDR.Share.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCDR.Backend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Zone> Zones { get; set; }
        public DbSet<CaseType> CaseTypes { get; set; }
        public DbSet<CodeAction> CodeActions { get; set; }
        public DbSet<FieldType> FieldTypes { get; set; }
        public DbSet<CodeType> CodeTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Zone>().HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<CaseType>().HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<CodeAction>().HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<FieldType>().HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<CodeType>().HasIndex(x => x.Name).IsUnique();
        }
    }
}