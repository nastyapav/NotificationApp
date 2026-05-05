using NotificationApp.Interfaces;
using Microsoft.Extensions.Logging;
using System;
namespace NotificationApp.Services
{
    public class EmailService : INotificationService
    {
        private readonly ILogger<EmailService> _logger;
        public string ServiceName
        {
            get {return "Email";}
        }
        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }
        public void Send(string message)
        {
            try
            {
                _logger.LogInformation("Начало отправки Email: " + message);
                //имитирую отправку email
                System.Threading.Thread.Sleep(500);
                //оно тут для демонстрации ошибки 
                //throw new Exception("Ошибка SMTP сервера");
                _logger.LogInformation("Email успешно отправлен");
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка при отправке Email: " + ex.Message);
                throw;
            }
        }
    }
}
