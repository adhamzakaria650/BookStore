using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    [PrimaryKey(nameof(UserId),nameof(BookId))]
    public class Wishlist
    {
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser ApplicationUser { get; set; }
        public string BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book{ get; set; }
    }
}