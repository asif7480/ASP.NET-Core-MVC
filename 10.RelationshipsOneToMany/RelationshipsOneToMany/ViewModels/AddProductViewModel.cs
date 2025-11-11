using RelationshipsOneToMany.Models;

namespace RelationshipsOneToMany.ViewModels
{
    public class AddProductViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public List<Category>? Categories { get; set; }
    }
}
