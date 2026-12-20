using CCDR.Share.Entities;
using Microsoft.EntityFrameworkCore;

namespace CCDR.Backend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public DbSet<Zone> Zones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Zone>().HasIndex(x => x.Name).IsUnique();
        }
    }
}
