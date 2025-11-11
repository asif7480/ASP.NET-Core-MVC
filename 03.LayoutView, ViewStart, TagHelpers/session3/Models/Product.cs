using System.ComponentModel.DataAnnotations;

namespace session3.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string Price { get; set; }
    }
}
