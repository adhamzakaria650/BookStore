using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class OTP
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser applicationUser { get; set; }
        public int Otp { get; set; }
        public DateTime CreatedAt{ get; set; }
        public DateTime ValidTo{ get; set; }
        public bool IsValid { get; set; }
        public OTP()
        {

        }
        public OTP(string UserID,int OTP)
        {
            this.UserId = UserID;
            this.Otp = OTP;
            this.CreatedAt = DateTime.UtcNow;
            this.ValidTo = DateTime.UtcNow.AddMinutes(10);
            this.IsValid = true;

        }

    }
}
