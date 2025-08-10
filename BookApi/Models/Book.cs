using System.ComponentModel.DataAnnotations;

namespace BookApi.Models
{
    public class Book
    {
        [Key]
        public string ISBN { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Range(1500, 3000)]
        public int PublicationYear { get; set; }
    }
}
