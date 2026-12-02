using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Discount { get; set; }
        public int Rate { get; set; }
        public string Description { get; set; } 
        public string ImageUrl { get; set; }
        public DateOnly PublicationYear { get; set; }
        public int SalesCount { get; set; }
        public int stockCount { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Category category { get; set; }
        public int PublisherId { get; set; }
        [ForeignKey(nameof(PublisherId))]
        public Publisher publisher { get; set; }
        public ICollection<Cart> carts { get; set; }
        public ICollection<AuthorBook> authorBooks { get; set; }
    }
}
