using DvDashboard.Api.Services.Interfaces;
using System.Net.Mail;
using System.Net;

namespace DvDashboard.Api.Services;

public class EmailService: IEmailService
{
    private readonly SmtpClient _smtpClient;

    private readonly string smtpServer;
    private readonly int smtpPort;
    private readonly string user;
    private readonly string password;
    private readonly string email;

    private readonly string logoUrl;

    public EmailService(IConfiguration configuration)
    {
        var emailSettings = configuration.GetSection("SMTP");

        smtpServer = emailSettings.GetValue<string>("Host");
        smtpPort = emailSettings.GetValue<int>("Port");
        user = emailSettings.GetValue<string>("User");
        password = emailSettings.GetValue<string>("Password");
        email = emailSettings.GetValue<string>("Email");
        var frontendUrl = configuration.GetValue<string>("FrontendUrl");
        logoUrl = $"{frontendUrl}/Prisma_Wortmarke_farbe.png";

        _smtpClient = new SmtpClient(smtpServer, smtpPort)
        {
            Credentials = new NetworkCredential(user, password),
            EnableSsl = true
        };
    }

    public async Task SendEmailAsync(string toAddress, string subject, string body)
    {
        try
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(email);
                mail.To.Add(toAddress);
                mail.Subject = subject;

                string styledBody = $@"
                    <html>
                        <body style='font-family: Arial, sans-serif; line-height: 1.6;'>
                            <div style='text-align: center; margin-bottom: 20px;'>
                                <img src='{logoUrl}' alt='Logo' style='max-height: 100px;'>
                            </div>
                            <div>{body}</div>
                        </body>
                    </html>";

                mail.Body = styledBody;
                mail.IsBodyHtml = true;

                Console.WriteLine("Email sent successfully!");
                await _smtpClient.SendMailAsync(mail);

                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while sending email: {ex.Message}");
            throw ex;
        }
    }
}
