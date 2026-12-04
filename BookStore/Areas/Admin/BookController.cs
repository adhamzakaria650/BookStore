using BookStore.DTOs.Response;
using BookStore.Utilites.Repo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Admin
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize($"{nameof(CD.SUPER_ADMIN_ROLE)},{nameof(CD.ADMIN_ROLE)}")]
    public class BookController : ControllerBase
    {
        private readonly IRepo<Book> _bookRepo;
        private readonly IRepo<Author> _authorRepo;
        private readonly IRepo<Category> _categoryRepo;
        private readonly IRepo<Publisher> _publisherRepo;
        private readonly IRepo<AuthorBook> _authorBookRepo;
        public BookController(IRepo<Book> bookRepo, IRepo<Author> authorRepo, IRepo<Category> categoryRepo, IRepo<Publisher> publisherRepo, IRepo<AuthorBook> authorBookRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _categoryRepo = categoryRepo;
            _publisherRepo = publisherRepo;
            _authorBookRepo = authorBookRepo;
        }
        [HttpGet(nameof(GetBooks))]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _bookRepo.GetAllAsync();
            if (books == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Books Not Found"
                });
            }
            return Ok(new APIResponse<GetBooksResponse>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = new GetBooksResponse() { Books = books }
            });
        }
        [HttpGet(nameof(GetAllAuthors))]
        public async Task<IActionResult> GetAllAuthors()
        {
            var Authors = await _authorRepo.GetAllAsync();
            if (Authors == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Authors Not Found"
                });
            }
            return Ok(new APIResponse<GetAllAuthorsResponse>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = new GetAllAuthorsResponse() { Authors = Authors }
            });
        }
        [HttpGet(nameof(GetAllCategories))]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryRepo.GetAllAsync();
            if (categories == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Categories Not Found"
                });
            }
            return Ok(new APIResponse<GetAllCategoriesResponse>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = new GetAllCategoriesResponse() { Categories = categories }
            });
        }
        [HttpGet(nameof(GetAllPublishers))]
        public async Task<IActionResult> GetAllPublishers()
        {
            var publishers = await _publisherRepo.GetAllAsync();
            if (publishers == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Publishers Not Found"
                });
            }
            return Ok(new APIResponse<GetAllPublishersResponse>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = new GetAllPublishersResponse() { Publishers = publishers }
            });
        }
        [HttpPost(nameof(CreateBook))]
        public async Task<IActionResult> CreateBook(CreateBookRequest createBookRequest)
        {
            foreach (var i in createBookRequest.AuthorId.Distinct().ToList())
            {
                var Author = await _authorRepo.GetOneAsync(Condition: a => a.Id == i);
                if (Author == null)
                {
                    return NotFound(new APIResponse<object>()
                    {
                        isSuccess = false,
                        Message = $"Author With ID {i} Not Found"
                    });
                }
            }
            var Category = await _categoryRepo.GetOneAsync(Condition: c => c.Id == createBookRequest.CategoryId);
            if (Category == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "category Not Found"
                });
            }
            var publisher = await _publisherRepo.GetOneAsync(Condition: p => p.Id == createBookRequest.PublisherId);
            if (publisher == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Publisher Not Found"
                });
            }
            var book = new Book()
            {
                Title = createBookRequest.Title,
                Price = createBookRequest.Price,
                Discount = createBookRequest.Discount,
                Description = createBookRequest.Description,
                PublicationYear = createBookRequest.PublicationYear,
                stockCount = createBookRequest.stockCount,
                CategoryId = createBookRequest.CategoryId,
                PublisherId = createBookRequest.PublisherId
            };
            var SavedBook = await _bookRepo.AddAsync(book);
            var result1 = await _bookRepo.SaveAsync();
            if (result1 == 0)
            {
                return BadRequest(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Can't Create This Book"
                });
            }
            foreach (var i in createBookRequest.AuthorId.Distinct().ToList())
            {
                await _authorBookRepo.AddAsync(new AuthorBook()
                {
                    AuthorId = i,
                    BookId = SavedBook.Entity.Id
                });
            }
            var result2 = await _authorBookRepo.SaveAsync();
            if(result2!= createBookRequest.AuthorId.Distinct().ToList().Count())
            {
                return BadRequest(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Can't Adding in AuthorBooks Table"
                });
            }
            return CreatedAtAction(nameof(GetBooks), new APIResponse<object>()
            {
                isSuccess = true,
                Message = "Created Succeessfully"
            });
        }
    }
}