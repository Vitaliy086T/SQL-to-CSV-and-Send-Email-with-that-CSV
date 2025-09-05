using System.Threading.Tasks;
namespace SqlToCsvEmailSender.Services
{
    public interface IEmailService
    {
        Task SendEmailWithCsvAttachmentAsync<T>(string sqlQuery, object parameters,
            string attachmentFileName, string subject = null);
    }
}