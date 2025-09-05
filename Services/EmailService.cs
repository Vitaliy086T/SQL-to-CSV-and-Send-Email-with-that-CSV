using SqlToCsvEmailSender.Models;
using SqlToCsvEmailSender.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SqlToCsvEmailSender.Services
{
    public class EmailService : IEmailService
    {
        private readonly IDatabaseService _databaseService;
        private readonly EmailSettings _emailSettings;

        public EmailService(IDatabaseService databaseService, EmailSettings emailSettings)
        {
            _databaseService = databaseService;
            _emailSettings = emailSettings;
        }

        public async Task SendEmailWithCsvAttachmentAsync<T>(
            string sqlQuery,
            object parameters,
            string attachmentFileName,
            string subject = null)
        {
            try
            {
                // Execute SQL query
                var data = await _databaseService.QueryAsync<T>(sqlQuery, parameters);

                // Convert to CSV
                var csvBytes = CsvConverter.ConvertToCsvBytes(data);

                // Log CSV content preview
                Console.WriteLine("CSV Preview:");
                Console.WriteLine(Encoding.UTF8.GetString(csvBytes));

                // Send email
                await SendEmailAsync(csvBytes, attachmentFileName, subject);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SendEmailWithCsvAttachmentAsync: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        private async Task SendEmailAsync(byte[] attachmentBytes, string attachmentFileName, string customSubject = null)
        {
            using var smtpClient = new SmtpClient(_emailSettings.SmtpServer)
            {
                Port = _emailSettings.SmtpPort,
                Credentials = new NetworkCredential(_emailSettings.Login, _emailSettings.Password),
                EnableSsl = _emailSettings.EnableSsl
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_emailSettings.From),
                Subject = customSubject ?? _emailSettings.Subject,
                Body = _emailSettings.Body,
                IsBodyHtml = true
            };

            message.To.Add(_emailSettings.To);

            // Add CSV attachment
            using var memoryStream = new MemoryStream(attachmentBytes);
            var attachment = new Attachment(memoryStream, attachmentFileName, "text/csv");
            message.Attachments.Add(attachment);

            try
            {
                await smtpClient.SendMailAsync(message);            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}