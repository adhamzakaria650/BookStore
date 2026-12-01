using Microsoft.AspNetCore.Authentication.Cookies;

namespace BookStore.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Book> books { get; set; }
    }
}
