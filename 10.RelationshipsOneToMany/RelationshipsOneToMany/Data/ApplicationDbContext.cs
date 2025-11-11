using Microsoft.EntityFrameworkCore;
using RelationshipsOneToMany.Models;

namespace RelationshipsOneToMany.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options): base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
