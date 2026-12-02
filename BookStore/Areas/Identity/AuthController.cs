using BookStore.Data;
using BookStore.DTOs.Response;
using BookStore.Models;
using BookStore.Utilites.EmailSender;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Identity
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        public AuthController(UserManager<ApplicationUser> userManager, IEmailSender emailSender, SignInManager<ApplicationUser> signInManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpPost(nameof(Register))]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            ApplicationUser user = new ApplicationUser
            {
                UserName = registerRequest.UserName,
                Email = registerRequest.Email,
                FirstName = registerRequest.FirstName,
                LastName = registerRequest.LastName
            };
            var result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Invalid Data",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            await _userManager.AddToRoleAsync(user,CD.CUSTOMER_ROLE);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = Url.Action(nameof(ConfirmEmail), "Auth", new { area = CD.IDENTITY_AREA, userId = user.Id, token }, Request.Scheme);
            await _emailSender.SendEmail(user.Email,"Email Confirmation",$"<h1>Clich<a href='{confirmationLink}'> here </a> to Confirm Your mail</h1>");
            return CreatedAtAction(nameof(Login), new APIResponse<object>
            {
                isSuccess = true,
                Message = "User Registered Successfully"
            });
        }
        [HttpPut(nameof(ConfirmEmail))]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "User not found"
                });
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Email confirmation failed"
                });
            }
            return CreatedAtAction(nameof(Login), new APIResponse<object>
            {
                isSuccess  =true,
                Message = "Email confirmed successfully"
            });
        }
        [HttpPost(nameof(Login))]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "User not found"
                });
            }
            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, true);
            if(!result.Succeeded)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Invalid credentials",
                });
            }
            return Ok(new APIResponse<object>
            {
                isSuccess = true,
                Message = "Login successful"
            });
        }
        [HttpPost(nameof(ForgetPassword))]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest)
        {
            var user = await _userManager.FindByEmailAsync(forgetPasswordRequest.Email);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess =false,
                    Message="User Not Found"
                });
            }
            int oo = new Random().Next(1000,10000);
            OTP otp = new OTP(user.Id,oo);
            await _context.OTPs.AddAsync(otp);
            await _context.SaveChangesAsync();
            await _emailSender.SendEmail(user.Email,"ForgetPassword", $"<h1> use This OTP {oo} to Change Your Password </h1>");


            return CreatedAtAction(nameof(VerifyOTP),new APIResponse<ForgetPasswordResponse>
            {
                isSuccess = true,
                Message = "otp Sended Succefully",
                Data = new ForgetPasswordResponse { UserId = user.Id }
            });
        }
        [HttpPost(nameof(VerifyOTP))]
        public async Task<IActionResult> VerifyOTP(VerifyOTPRequest verifyOTPRequest)
        {
            var user = await _userManager.FindByIdAsync(verifyOTPRequest.UserID);
            if (user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess =false,
                    Message = "User Not Found"
                });
            }
            var validOTP = _context.OTPs.LastOrDefault(o => o.UserId == user.Id&&o.IsValid==true);
            if (validOTP == null||validOTP.Otp!=verifyOTPRequest.OTP)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Invalid / Expired OTP"
                });
            }
            validOTP.IsValid = false;
            await _context.SaveChangesAsync();
            var Token =  await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok(new APIResponse<VerifyOTPResponse>
            {
                isSuccess = true,
                Message = "Correct OTP Now You Can Reset Your Password",
                Data =new VerifyOTPResponse { UserID = user.Id,Token = Token}
            });
        }
        [HttpPut(nameof(ResetPassword))]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest resetPasswordRequest)
        {
            var user = await _userManager.FindByIdAsync(resetPasswordRequest.UserID);
            if(user == null)
            {
                return NotFound(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "User Not Found"
                });
            }
            var result = await _userManager.ResetPasswordAsync(user,resetPasswordRequest.Token,resetPasswordRequest.NewPassword);
            if (!result.Succeeded)
            {
                return BadRequest(new APIResponse<object>
                {
                    isSuccess = false,
                    Message = "Password can't Updated Successfully",
                    Errors = result.Errors.Select(e=>e.Description)
                });
            }
            return Ok(new APIResponse<object>
            {
                isSuccess = true,
                Message = "Password Updated Successfully",
            });
        }
    }
}