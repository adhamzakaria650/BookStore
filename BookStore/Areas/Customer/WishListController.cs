using BookStore.Utilites.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Customer
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class WishListController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepo<Wishlist> _wishListRepo;
        private readonly IRepo<Book> _bookRepo;

        public WishListController(UserManager<ApplicationUser> userManager, IRepo<Wishlist> wishListRepo, IRepo<Book> bookRepo)
        {
            _userManager = userManager;
            _wishListRepo = wishListRepo;
            _bookRepo = bookRepo;
        }
        [HttpGet(nameof(ShowWishList))]
        public async Task<IActionResult> ShowWishList()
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
            var UserWishListBooks = await _wishListRepo.GetAllAsync(Condition: w => w.UserId == user.Id, Includes: [w => w.Book]);
            if (UserWishListBooks == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Your WishList Is Empty"
                });
            }
            return Ok(new APIResponse<List<Wishlist>>()
            {
                isSuccess = true,
                Message = "Data Retrieved Successfully",
                Data = UserWishListBooks
            });
        }
        [HttpPut(nameof(AddOrRemoveFromWishList))]
        public async Task<IActionResult> AddOrRemoveFromWishList(AddOrRemoveFromWishListRequest addOrRemoveFromWishListRequest)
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
            var book = await _bookRepo.GetOneAsync(Condition: b => b.Id == addOrRemoveFromWishListRequest.BookId);
            if (book == null)
            {
                return NotFound(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Book NotFound"
                });
            }
            var BookInTheWishList = await _wishListRepo.GetOneAsync(Condition: w => w.UserId == user.Id && w.BookId == addOrRemoveFromWishListRequest.BookId);
            if (BookInTheWishList == null)
            {
                await _wishListRepo.AddAsync(new Wishlist()
                {
                    UserId = user.Id,
                    BookId = addOrRemoveFromWishListRequest.BookId
                });
            }
            else
            {
                _wishListRepo.Remove(BookInTheWishList);
            }
            var result = await _wishListRepo.SaveAsync();
            if(result == 0)
            {
                return BadRequest(new APIResponse<object>()
                {
                    isSuccess = false,
                    Message = "Problem While Modifing The State Of the Book In Your WishList"
                });
            }
            return Ok(new APIResponse<object>()
            {
                isSuccess = true,
                Message = "State Modified Successfully"
            });
        }
    }
}