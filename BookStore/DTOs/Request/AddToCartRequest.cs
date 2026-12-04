namespace BookStore.DTOs.Request
{
    public class AddToCartRequest
    {
        public int BookId { get; set; }
        public int Quantity { get; set; }
    }
}
