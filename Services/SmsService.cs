using NotificationApp.Interfaces;
using Microsoft.Extensions.Logging;
using System;
namespace NotificationApp.Services
{
    public class SmsService : INotificationService
    {
        private readonly ILogger<SmsService> _logger;
        public string ServiceName
        {
            get {return "SMS";}
        }
        public SmsService(ILogger<SmsService> logger)
        {
            _logger = logger;
        }
        public void Send(string message)
        {
            try
            {
                _logger.LogInformation("Начало отправки SMS: " + message);
                //имитирую отправку SMS
                System.Threading.Thread.Sleep(500);
                _logger.LogInformation("SMS успешно отправлено");
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка при отправке SMS: " + ex.Message);
                throw;
            }
        }
    }
}