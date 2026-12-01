using System.ComponentModel.DataAnnotations;

namespace BookStore.DTOs.Request
{
    public class LoginRequest
    {
        [EmailAddress,DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
