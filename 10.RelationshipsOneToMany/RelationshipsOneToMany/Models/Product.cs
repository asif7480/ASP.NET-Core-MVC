using Microsoft.EntityFrameworkCore;

namespace RelationshipsOneToMany.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ?ProductName { get; set; }

        [Precision(10,2)]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }  // foreign key
        public Category Category { get; set; }  // Navigating Property
    }
}
