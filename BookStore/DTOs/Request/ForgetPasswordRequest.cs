using System.ComponentModel.DataAnnotations;

namespace BookStore.DTOs.Request
{
    public class ForgetPasswordRequest
    {
        [EmailAddress,DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
