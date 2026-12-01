namespace BookStore.DTOs.Request
{
    public class VerifyOTPRequest
    {
        public string UserID { get; set; }
        public int OTP { get; set; }

    }
}
