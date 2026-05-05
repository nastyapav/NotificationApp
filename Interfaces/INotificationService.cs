namespace NotificationApp.Interfaces
{
    public interface INotificationService
    {
        string ServiceName {get;}
        void Send(string message);
    }
}