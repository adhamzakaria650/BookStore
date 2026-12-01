using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    [PrimaryKey(nameof(UserId),nameof(BookId))]
    public class Cart
    {
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser applicationUser { get; set; }
        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book book { get; set; }
        public int Quantity { get; set; }
    }
}
