using System.ComponentModel.DataAnnotations;

namespace CrudWithFileUploading.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]        
        public string? Title { get; set; }

        [Required]
        public string? Description { get; set; }

        public string? FilePath { get; set; }
    }
}
