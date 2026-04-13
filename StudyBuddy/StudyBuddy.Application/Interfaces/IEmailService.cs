namespace StudyBuddy.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailConfirmationAsync(string toEmail, string fullName, string token);
    }
}
