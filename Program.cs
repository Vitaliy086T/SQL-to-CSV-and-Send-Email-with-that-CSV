using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlToCsvEmailSender.Models;
using SqlToCsvEmailSender.Services;
using System;
using System.IO;
using System.Threading.Tasks;
namespace SqlToCsvEmailSender
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Setup configuration
            
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.secret.json", optional: false, reloadOnChange: true)
                .Build();

            var serviceProvider = new ServiceCollection()
                .AddSingleton<IConfiguration>(configuration)
                .AddTransient<IDatabaseService>(provider =>
                {
                    var connectionString = configuration.GetConnectionString("DefaultConnection");
                    return new DatabaseService(connectionString);
                })
                .AddSingleton(provider =>
                {
                    var emailSettings = new EmailSettings();
                    configuration.GetSection("EmailSettings").Bind(emailSettings);
                    return emailSettings;
                })
                .AddTransient<IEmailService, EmailService>()
                .BuildServiceProvider();
            try
            {
                
                var emailService = serviceProvider.GetService<IEmailService>();
                var emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>();
                var databaseService = serviceProvider.GetService<IDatabaseService>();
                // Your SQL query and parameters
                string sqlQuery = @"
                   SELECT count(*)
                   FROM product_main";
                var parameters = new { StartDate = DateTime.Now.AddDays(-30) };
                // Send email
                var dataTable = await databaseService.QueryDataTableAsync(sqlQuery, parameters);
                Console.WriteLine($"Rows returned: {dataTable.Rows.Count}");

                await emailService.SendEmailWithCsvAttachmentAsync<dynamic>(
                    sqlQuery,
                    parameters,
                    "Count of products.csv",
                    "Email with attachment");
                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}