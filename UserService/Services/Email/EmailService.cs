
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
//using System.Net.Mail;
using Microsoft.Extensions.Configuration;


namespace UserService.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }
        public async Task SendEmailAsync(string to, string subject, string body)
        {

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress("Sender Name", "nmrh132@gmail.com"));
            email.To.Add(new MailboxAddress("Receiver Name", to));

            email.Subject = "Testing out email sending";
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = "<b>Hello all the way from the land of C#</b>"
            };

            using (var smtp = new SmtpClient())
            {
                smtp.Connect("smtp.gmail.com", 25, false);

                // Note: only needed if the SMTP server requires authentication
                smtp.Authenticate("nmrh132@gmail.com", "tjfm dkys hjpi aqrr");

                smtp.Send(email);
                smtp.Disconnect(true);
            }
            //var email = new MimeMessage();
            //email.From.Add(MailboxAddress.Parse(_config["EmailSettings:From"]));
            //email.To.Add(MailboxAddress.Parse(to));
            //email.Subject = subject;
            //email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = body };

            //using var smtp = new SmtpClient();
            //await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            //await smtp.AuthenticateAsync(_config["EmailSettings:Username"], _config["EmailSettings:Password"]);
            //await smtp.SendAsync(email);
            //await smtp.DisconnectAsync(true);
        }
        //public async Task SendEmailAsync(string toEmail, string subject, string body)
        //{
        //// Connect to SMTP server
        //var port = int.Parse(_config["EmailSettings:Port"]);
        //var smtpServer = _config["EmailSettings:SmtpServer"];
        //using var smtp = new SmtpClient(smtpServer, port);
        ////smtp.EnableSsl = true;
        //smtp.UseDefaultCredentials = false;
        //smtp.Credentials = new System.Net.NetworkCredential(_config["EmailSettings:Username"], _config["EmailSettings:Password"]);
        //var message = new MailMessage(_config["EmailSettings:From"], toEmail, subject, body);
        //try
        //{
        //    await smtp.SendMailAsync(message);
        //}
        //catch (Exception ex)
        //{
        //    // Handle exception (e.g., log it)
        //    throw new Exception("Failed to send email", ex);

        //}

        //}
    }
}
