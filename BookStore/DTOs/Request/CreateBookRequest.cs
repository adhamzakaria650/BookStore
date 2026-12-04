using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.DTOs.Request
{
    public class CreateBookRequest
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Discount { get; set; }
        public string Description { get; set; }
        public DateOnly PublicationYear { get; set; }
        public int stockCount { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
        public List<int> AuthorId { get; set; }
    }
}
