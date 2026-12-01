namespace BookStore.DTOs
{
    public class APIResponse<T>
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
