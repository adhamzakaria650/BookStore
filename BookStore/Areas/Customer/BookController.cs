using BookStore.Data;
using BookStore.DTOs.Response;
using BookStore.Models;
using BookStore.Utilites.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Customer
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IRepo<Book> _bookRepo;
        private readonly IRepo<Category> _categoryRepo;
        private readonly IRepo<AuthorBook> _authorBookRepo;
        public BookController(IRepo<Book> bookRepo, IRepo<Category> categoryRepo, IRepo<AuthorBook> authorBookRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _authorBookRepo = authorBookRepo;
        }

        [HttpGet(nameof(SearchBooks))]
        public async Task<IActionResult> SearchBooks(SearchBooksRequest SearchBooksRequest)
        {
            if(string.IsNullOrEmpty(SearchBooksRequest.BookName)|| string.IsNullOrWhiteSpace(SearchBooksRequest.BookName))
            {
                return BadRequest(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book Name is required"
                });
            }
            var books = await _bookRepo.GetAllAsync(x => x.Title.Contains(SearchBooksRequest.BookName));
            if (!books.Any())
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message="Books NotFound"
                });
            }
            return Ok(new APIResponse<SearchBooksResponse>()
            {
                isSuccess = true,
                Message = "Books Retrieved Successfully",
                Data = new SearchBooksResponse(){books = books}
            });
        }
        [HttpGet(nameof(GetHighestPurchaseFrequencyBooks))]
        public async Task<IActionResult> GetHighestPurchaseFrequencyBooks()
        {
            var books = await _bookRepo.GetAllAsync(OrderBy: b => b.SalesCount,Skip:0,Take:5);
            if (!books.Any())
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "No Books Found"
                });
            }
            return Ok(new APIResponse<GetHighestPurchaseFrequencyBooksResponse>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = new GetHighestPurchaseFrequencyBooksResponse() { Highestbooks = books}
            });
        }
        [HttpGet(nameof(GetFlashSaleBooks))]
        public async Task<IActionResult> GetFlashSaleBooks()
        {
            var books = await _bookRepo.GetAllAsync(Condition:b=>b.Discount>60&&b.stockCount<=10);
            if (!books.Any())
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "No Retrieved Data"
                });
            }
            return Ok(new APIResponse<GetFlashSaleBooksResponse>()
            {
                isSuccess = true,
                Message = "Books Retrieved Successfully",
                Data = new GetFlashSaleBooksResponse() {FlaseSaleBooks = books}
            });
        }
        public async Task<IActionResult> GetBooksWithCategories(GetBooksWithCategoriesRequest getBooksWithCategoriesRequest)
        {
            var books = await _bookRepo.GetAllAsync(Includes: [b => b.category, b => b.publisher]);
            if (getBooksWithCategoriesRequest.CategoryId != null)
            {
                books = books.Where(b=>b.CategoryId==getBooksWithCategoriesRequest.CategoryId).ToList();
            }
            var categories = await _categoryRepo.GetAllAsync();
            var Authors = await _authorBookRepo.GetAllAsync(Includes: [a=>a.book, a => a.author]);
            if(!books.Any()|| !Authors.Any()|| !categories.Any())
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Data Not Found"
                });
            }
            return Ok(new APIResponse<GetBooksWithCategoriesResponse>()
            {
                isSuccess = true,
                Message = "Data Retrived Successfully",
                Data = new GetBooksWithCategoriesResponse() { books = books, categories = categories, authorBooks = Authors }
            });
        }
    }
}