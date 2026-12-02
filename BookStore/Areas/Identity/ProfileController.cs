using BookStore.DTOs.Response;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Identity
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet(nameof(Profile))]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "User Not Found",
                });
            }
            var ProfileData = new ProfileResponse()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return Ok(new APIResponse<ProfileResponse>
            {
                isSuccess = true,
                Message = "data retrieved Successfully",
                Data = ProfileData
            });
        }
        [HttpPut(nameof(UpdateProfile))]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest updateProfileRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "User Not Found",
                });
            }
            user.FirstName = updateProfileRequest.FirstName;
            user.LastName = updateProfileRequest.LastName;
            user.PhoneNumber = updateProfileRequest.PhoneNumber;
            user.Email = updateProfileRequest.Email;
            var result = await _userManager.UpdateAsync(user);
            if(!result.Succeeded)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "There Is A Problem While Updating Info",
                    Errors = result.Errors.Select(e=>e.Description)
                });
            }
            return Ok(new APIResponse<object>
            {
                isSuccess = true,
                Message = "Info Updated Successfully",
            });
        }
    }
}