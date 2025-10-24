using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;


namespace RentalSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IConfigurationSection emailSettings;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            emailSettings = _configuration.GetSection("SmtpSettings");
        }
        public async Task<bool> SendEmailAsync(string toEmail, long otp)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["SenderEmail"]));
                email.To.Add(new MailboxAddress("", toEmail));
                email.Subject = "Your Verification Code";

                // HTML Email Body with OTP
                string body = $@"
        <html>
        <head>
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    background-color: #f4f4f4;
                    text-align: center;
                    padding: 20px;
                }}
                .container {{
                    max-width: 600px;
                    margin: 0 auto;
                    background: #ffffff;
                    padding: 20px;
                    border-radius: 10px;
                    box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.1);
                }}
                h2 {{
                    color: #333;
                }}
                p {{
                    color: #555;
                    font-size: 16px;
                }}
                .otp-code {{
                    display: inline-block;
                    font-size: 24px;
                    font-weight: bold;
                    color: #007BFF;
                    background: #f8f9fa;
                    padding: 10px 20px;
                    margin-top: 20px;
                    border-radius: 5px;
                    border: 1px dashed #007BFF;
                }}
                .footer {{
                    margin-top: 20px;
                    font-size: 12px;
                    color: #999;
                }}
            </style>
        </head>
        <body>
            <div class='container'>
                <h2>Email Verification</h2>
                <p>Hello,</p>
                <p>Your verification code is:</p>
                <div class='otp-code'>{otp}</div>
                <p class='footer'>If you didn't request this, please ignore this email.</p>
            </div>
        </body>
        </html>";

                email.Body = new TextPart("html") { Text = body };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(emailSettings["Server"], int.Parse(emailSettings["Port"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["Password"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return true; // Email sent successfully
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
        }

        internal async Task SendEmailAsync(string email, string v1, string v2)
        {
            throw new NotImplementedException();
        }
    }
}
