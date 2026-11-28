using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Models;

namespace Syllabus.Api
{
    public class SyllabusDbContext : DbContext
    {
        public SyllabusDbContext(
            DbContextOptions<SyllabusDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .Property(x => x.Role)
                .HasConversion<string>();
        }

        public DbSet<User> Users => Set<User>();
    }
}
