namespace BookStore.Utilites.EmailSender
{
    public interface IEmailSender
    {
        Task SendEmail(string to, string subject, string body);
    }
}
