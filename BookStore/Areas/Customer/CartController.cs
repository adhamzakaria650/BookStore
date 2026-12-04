using BookStore.Utilites.Repo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Customer
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepo<Book> _bookRepo;
        private readonly IRepo<Cart> _cartRepo;
        public CartController(UserManager<ApplicationUser> userManager, IRepo<Book> bookRepo, IRepo<Cart> cartRepo)
        {
            _userManager = userManager;
            _bookRepo = bookRepo;
            _cartRepo = cartRepo;
        }
        [HttpGet(nameof(ShowCart))]
        public async Task<IActionResult> ShowCart()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "User NotFound"
                });
            }
            var UserBooks = await _cartRepo.GetAllAsync(Condition: c => c.UserId == user.Id, Includes: [c=>c.book]);
            if (UserBooks == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Cart Is Empty"
                });
            }
            return Ok(new APIResponse<List<Cart>>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = UserBooks
            });
        }
        [HttpPost(nameof(AddToCart))]
        public async Task<IActionResult> AddToCart(AddToCartRequest addToCartRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "User NotFound"
                });
            }
            var book = await _bookRepo.GetOneAsync(Condition: b => b.Id == addToCartRequest.BookId);
            if (book == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book NotFound"
                });
            }
            if (book.stockCount < addToCartRequest.Quantity)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Quntity NotValid"
                });
            }
            await _cartRepo.AddAsync(new Cart()
            {
                UserId = user.Id,
                BookId = book.Id,
                Quantity = addToCartRequest.Quantity
            });
            var result1 = await _cartRepo.SaveAsync();
            if (result1 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Adding To Cart"
                });
            }
            book.stockCount -= addToCartRequest.Quantity;
            var result2 = await _bookRepo.SaveAsync();
            if (result2 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Decreasing Book Quantity"
                });
            }
            return Ok(new APIResponse<object>
            {
                isSuccess = true,
                Message = "Added To Cart Successfully"
            });
        }
        [HttpPut(nameof(IncreaseQuantity))]
        public async Task<IActionResult> IncreaseQuantity(IncreaseQuantityRequest increaseQuantityRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "User NotFound"
                });
            }
            var book = await _bookRepo.GetOneAsync(Condition: b => b.Id == increaseQuantityRequest.BookId);
            if (book == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book NotFound"
                });
            }
            if (book.stockCount == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Quntity NotValid"
                });
            }
            var UserBook = await _cartRepo.GetOneAsync(Condition: c => c.BookId == book.Id && c.UserId == user.Id);
            if (UserBook == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "item NotFound In Your Cart"
                });
            }
            UserBook.Quantity++;
            var result1 = await _cartRepo.SaveAsync();
            if (result1 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Modifing Quantity In Your Cart"
                });
            }
            book.stockCount--;
            var result2 = await _bookRepo.SaveAsync();
            if (result2 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Modifing Quantity of The Book"
                });
            }
            return Ok(new APIResponse<object>()
            {
                isSuccess = true,
                Message = "Quantity Modified Successfully"
            });
        }
        [HttpPut(nameof(DecreaseQuantity))]
        public async Task<IActionResult> DecreaseQuantity(DecreaseQuantityRequest decreaseQuantityRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "User NotFound"
                });
            }
            var book = await _bookRepo.GetOneAsync(Condition: b => b.Id == decreaseQuantityRequest.BookId);
            if (book == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book NotFound"
                });
            }
            var UserBook = await _cartRepo.GetOneAsync(Condition: c => c.BookId == book.Id && c.UserId == user.Id);
            if (UserBook == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Item NotFound In Your Cart"
                });
            }
            if (UserBook.Quantity == 1)
            {
                _cartRepo.Remove(UserBook);
            }
            else
            {
                UserBook.Quantity--;
            }
            var result1 = await _cartRepo.SaveAsync();
            if (result1 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Modifing Quantity In Your Cart"
                });
            }
            book.stockCount++;
            var result2 = await _bookRepo.SaveAsync();
            if (result2 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Modifing Quantity of The Book"
                });
            }
            return Ok(new APIResponse<object>()
            {
                isSuccess = true,
                Message = "Quantity Modified Successfully"
            });
        }
        [HttpDelete(nameof(DeleteBookFromCart))]
        public async Task<IActionResult> DeleteBookFromCart(DeleteBookFromCartRequest deleteBookFromCartRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "User NotFound"
                });
            }
            var book = await _bookRepo.GetOneAsync(Condition: b => b.Id == deleteBookFromCartRequest.BookId);
            if (book == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book NotFound"
                });
            }
            var UserBook = await _cartRepo.GetOneAsync(Condition: c => c.BookId == book.Id && c.UserId == user.Id);
            if (UserBook == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Item NotFound In Your Cart"
                });
            }
            _cartRepo.Remove(UserBook);
            var result1 = await _cartRepo.SaveAsync();
            if (result1 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Removing This Item From Your Cart"
                });
            }
            book.stockCount += UserBook.Quantity;
            var result2 = await _bookRepo.SaveAsync();
            if (result2 == 0)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Problem While Modifing Book Quantity"
                });
            }
            return Ok(new APIResponse<object>()
            {
                isSuccess = true,
                Message = "Item Removed Successfully Fromyour Cart"
            });
        }
    }
}