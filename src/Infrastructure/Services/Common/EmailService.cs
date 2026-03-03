using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    internal sealed class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly string _SengridApiKey;
        private readonly string _SenderEmail;
        private readonly string _EmailTemplate;
        private readonly string _ApplicationLogo;

        public EmailService(ILogger<EmailService> logger, ISitePreferenceService sitePreferenceService)
        {
            _logger = logger;

            var result = sitePreferenceService
                .GetPreferences(
                    SitePreferenceOptions.sengrid_api_key,
                    SitePreferenceOptions.sender_email,
                    SitePreferenceOptions.email_template,
                    SitePreferenceOptions.application_logo
                );

            _SengridApiKey = result
                .FirstOrDefault(x => x.SiteKey == SitePreferenceOptions.sengrid_api_key.ToString())?
                .Value ?? string.Empty;

            _SenderEmail = result
                .FirstOrDefault(x => x.SiteKey == SitePreferenceOptions.sender_email.ToString())?
                .Value ?? string.Empty;

            _EmailTemplate = result
                .FirstOrDefault(x => x.SiteKey == SitePreferenceOptions.email_template.ToString())?
                .Value ?? string.Empty;

            _ApplicationLogo = result
                .FirstOrDefault(x => x.SiteKey == SitePreferenceOptions.application_logo.ToString())?
                .Value ?? string.Empty;
        }

        public async Task<bool> SendEmailAsync(EmailOptions emailOptions)
        {
            try
            {
                return await Task.FromResult(true);

                var contents = emailOptions.Body;

                contents = _EmailTemplate.Replace("{{email_contents}}", contents);
                contents = contents.Replace("{{application_logo}}", _ApplicationLogo);

                var client = new SendGridClient(_SengridApiKey);
                var from = new EmailAddress(_SenderEmail, emailOptions.SenderDisplayName);

                foreach (var recipient_email in emailOptions.RecipientEmails)
                {
                    var to = new EmailAddress(recipient_email);
                    var message = MailHelper.CreateSingleEmail(from, to, emailOptions.Subject, contents, contents);
                    var response = await client.SendEmailAsync(message);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return await Task.FromResult(false);
        }
    }
}
