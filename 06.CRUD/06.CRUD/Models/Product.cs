using Microsoft.EntityFrameworkCore;

namespace _06.CRUD.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }

        public string ProductDescription { get; set; }

        [Precision(8,2)]
        public decimal Price { get; set; }
    }
}
