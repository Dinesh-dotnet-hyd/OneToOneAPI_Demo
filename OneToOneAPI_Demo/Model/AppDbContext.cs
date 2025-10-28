using Microsoft.EntityFrameworkCore;

namespace OneToOneAPI_Demo.Model
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passport { get; set; }
    }
}
