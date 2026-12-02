using System.ComponentModel.DataAnnotations;

namespace BookStore.DTOs.Request
{
    public class UpdatePasswordRequest
    {
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
    }
}