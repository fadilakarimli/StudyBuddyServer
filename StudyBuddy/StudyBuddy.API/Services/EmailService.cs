using System.Net;
using System.Net.Mail;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.API.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailConfirmationAsync(string toEmail, string fullName, string token)
        {
            var host = _configuration["Email:SmtpHost"] ?? throw new Exception("Email:SmtpHost config yoxdur");
            var port = int.TryParse(_configuration["Email:SmtpPort"], out var parsedPort) ? parsedPort : 587;
            var from = _configuration["Email:From"] ?? throw new Exception("Email:From config yoxdur");
            var username = _configuration["Email:Username"] ?? throw new Exception("Email:Username config yoxdur");
            var password = _configuration["Email:Password"] ?? throw new Exception("Email:Password config yoxdur");
            var enableSsl = bool.TryParse(_configuration["Email:EnableSsl"], out var parsedEnableSsl) ? parsedEnableSsl : true;
            var baseUrl = _configuration["Application:BaseUrl"] ?? "https://localhost:7275";

            var confirmationLink = $"{baseUrl.TrimEnd('/')}/api/auth/confirm-email?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(token)}";

            var body = $"Salam {fullName},<br/><br/>Qeydiyyati tamamlamaq ucun asagidaki linke klik edin:<br/><a href=\"{confirmationLink}\">Emaili tesdiq et</a><br/><br/>Tesekkurler.";

            using var message = new MailMessage(from, toEmail)
            {
                Subject = "StudyBuddy - Email Tesdiqi",
                Body = body,
                IsBodyHtml = true
            };

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Credentials = new NetworkCredential(username, password)
            };

            await client.SendMailAsync(message);
        }
    }
}
