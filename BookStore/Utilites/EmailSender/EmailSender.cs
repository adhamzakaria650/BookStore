using System.Net;
using System.Net.Mail;

namespace BookStore.Utilites.EmailSender
{
    public class EmailSender : IEmailSender
    {
        public async Task SendEmail(string to, string subject, string body)
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("zakariaadham650@gmail.com", "gzed wkpp gfcv demy"),
                EnableSsl = true,
                UseDefaultCredentials = false
            };

            var mailMessage = new MailMessage("zakariaadham650@gmail.com", to, subject, body) {
                IsBodyHtml = true
            };
            await client.SendMailAsync(mailMessage);
        }
    }
}
