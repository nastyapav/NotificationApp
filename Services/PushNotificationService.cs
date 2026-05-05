using NotificationApp.Interfaces;
using Microsoft.Extensions.Logging;
using System;
namespace NotificationApp.Services
{
    public class PushNotificationService: INotificationService
    {
        private readonly ILogger<PushNotificationService> _logger;
        public string ServiceName
        {
            get {return "Push";}
        }
        public PushNotificationService(ILogger<PushNotificationService> logger)
        {
            _logger = logger;
        }
        public void Send(string message)
        {
            try
            {
                _logger.LogInformation("Начало отправки Push-уведомления: " + message);
                //имитирую отправку Push
                System.Threading.Thread.Sleep(500);
                _logger.LogInformation("Push-уведомление успешно отправлено");
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка при отправке Push: " + ex.Message);
                throw;
            }
        }
    }
}