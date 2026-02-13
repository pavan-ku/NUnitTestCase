using MailKit.Security;
using Microsoft.Extensions.Options;
using Naava.Common;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Interfaces;
using System.Net.Mail;
using System.Net.Mime;

namespace Naava.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailConfig _mailSettings;
        public EmailService(IOptions<EmailConfig> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }
        public async Task<bool> SendEmailAsync(EmailRequest mailRequest, Dictionary<string, string>? imageDict)
        {
            var email = new MailMessage();
            email.Sender = new MailAddress(_mailSettings.Mail);
            foreach (var to in mailRequest.ToEmail.GetNonNullArray())
            {
                email.To.Add(new MailAddress(to));
            }
            foreach (var cc in mailRequest.CC.GetNonNullArray())
            {
                email.To.Add(new MailAddress(cc));
            }
            email.Subject = mailRequest.Subject;
            if (mailRequest.Attachments != null)
            {
                byte[] fileBytes;
                foreach (var file in mailRequest.Attachments)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            fileBytes = ms.ToArray();
                            var att = new Attachment(new
                            MemoryStream(fileBytes), file.FileName, "image/png");
                            email.Attachments.Add(att);

                        }
                    }
                }
            }

            if (imageDict.IsNullOrAny())
            {
                AlternateView htmlView =
                AlternateView.CreateAlternateViewFromString(mailRequest.HtmlBody, null,
                MediaTypeNames.Text.Html);
                ContentType contentType = new ContentType("image/png");
                foreach (var keyValuePair in imageDict)
                {
                    LinkedResource linkedImage = new LinkedResource(new
                    MemoryStream(File.ReadAllBytes(keyValuePair.Value)), contentType)
                    {
                        ContentId = keyValuePair.Key
                    };

                    htmlView.LinkedResources.Add(linkedImage);
                }

                email.AlternateViews.Add(htmlView);

            }
            email.Body = mailRequest.TextBody;
            var smtp = new MailKit.Net.Smtp.SmtpClient();
            smtp.Connect(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            smtp.Authenticate(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync((MimeKit.MimeMessage)email);
            smtp.Disconnect(true);
            return true;

        }
    }
}
