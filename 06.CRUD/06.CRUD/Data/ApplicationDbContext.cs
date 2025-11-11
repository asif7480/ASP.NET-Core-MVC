using _06.CRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace _06.CRUD.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options): base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}
