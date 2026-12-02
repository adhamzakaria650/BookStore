namespace BookStore.DTOs.Response
{
    public class GetBooksWithCategoriesResponse
    {
        public List<Book> books { get; set; }
        public List<Category> categories { get; set; }
        public List<AuthorBook> authorBooks { get; set; }
    }
}
