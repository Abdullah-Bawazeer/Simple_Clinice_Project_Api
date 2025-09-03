using MailKit.Net.Smtp;
using MimeKit;
using SimpleClinic.Services.IServices;

namespace SimpleClinic.Services
{
    public class SendEmailService:ISendEmailService
    {
       
        public async Task SendRegistrationEmailAsync(string email, string patientName, DateTime date)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Bawazeer Clinice", "abdullahbawazeer611@gmail.com"));
            message.To.Add(new MailboxAddress(patientName, email));
            message.Subject = "تم حجز موعد بنجاح";
            message.Body = new TextPart("plain")
            {
                Text = $"{patientName} There is Appointment Added Successfully in Bawazeer Clinic at date {date}"
            };

            using var client = new SmtpClient();
            try
            {
                // Gmail SMTP server
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                // كلمة مرور التطبيق (app password) إذا كنت تستخدم 2FA في حساب جوجل
                await client.AuthenticateAsync("abdullahbawazeer611@gmail.com", "abb@712433749");

                await client.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
            finally
            {
                if (client.IsConnected)
                    await client.DisconnectAsync(true);
            }

        }

        //private async Task SendEmailMessage(string email, string patientName, DateTime date)
        //{
        //    var subject = "Welcome to LMS";
        //    var body = $"Hi, {patientName}\n" +
        //               $" Your Appointmnet Registred success as {date} !";

        //    var message = new MailMessage
        //    {
        //        From = new MailAddress("abdullahbawazeer611@gmail.com"),
        //        Subject = subject,
        //        Body = body,
        //        IsBodyHtml = true
        //    };
        //    message.To.Add(email);

        //    using (var smtp = new SmtpClient("smtp.gmail.com", 587))
        //    {
        //        smtp.Credentials = new NetworkCredential("yara.emad4869@gmail.com", "einp wvgz mgvc bisk");
        //        smtp.EnableSsl = true;
        //        await smtp.SendMailAsync(message);
        //    }
        //}

    }
}
