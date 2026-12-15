using System.Net;
using System.Net.Mail;

namespace ShopApp.EmailServices
{
    public class SMTPEmailSender : IEmailSender
    {
        private readonly string host;
        private readonly int port;
        private readonly bool enableSSL;
        private readonly string username;
        private readonly string password;
        public SMTPEmailSender(string _host, int _port, bool _enableSSL, string _username, string _password)
        {
            this.host = _host;
            this.port = _port;
            this.enableSSL = _enableSSL;
            this.username = _username;
            this.password = _password;
        }
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var client = new SmtpClient(this.host, this.port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = this.enableSSL
            };
            return client.SendMailAsync(new MailMessage(this.username, email, subject, htmlMessage)
            {
                IsBodyHtml = true
            });
        }
    }
}
