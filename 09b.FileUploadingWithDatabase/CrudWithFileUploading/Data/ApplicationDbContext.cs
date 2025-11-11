using CrudWithFileUploading.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudWithFileUploading.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options): base(options)
        {

        }

        public DbSet<Document> Documents { get; set; }
    }
}
