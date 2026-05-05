using NotificationApp.Interfaces;
using Microsoft.Extensions.Logging;
using System;
namespace NotificationApp
{
    public class NotificationSender
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationSender> _logger;
        public NotificationSender(INotificationService notificationService, ILogger<NotificationSender> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }
        public void SendNotification(string message)
        {
            try
            {
                _logger.LogInformation("NotificationSender начал отправку через " + _notificationService.ServiceName);
                _notificationService.Send(message);
                _logger.LogInformation("NotificationSender завершил отправку");
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка в NotificationSender: " + ex.Message);
                throw;
            }
        }
    }
}