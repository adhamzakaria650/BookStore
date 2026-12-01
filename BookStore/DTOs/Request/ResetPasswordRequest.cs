using System.ComponentModel.DataAnnotations;

namespace BookStore.DTOs.Request
{
    public class ResetPasswordRequest
    {
        public string UserID { get; set; }
        public string Token { get; set; }
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [DataType(DataType.Password),Compare(nameof(NewPassword))]
        public string ConfirmNewPassword { get; set; }

    }
}
