using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    [PrimaryKey(nameof(AuthorId),nameof(BookId))]
    public class AuthorBook
    {
        public int AuthorId { get; set; }
        [ForeignKey(nameof(AuthorId))]
        public Author author { get; set; }
        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book book { get; set; }

    }
}
