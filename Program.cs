using Microsoft.Extensions.DependencyInjection;
using NotificationApp.Interfaces;
using NotificationApp.Services;
using System;
using System.Windows.Forms;
namespace NotificationApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();
            //pегистрирую логгер 
            services.AddLogging();
            //pегистрирую сервисы уведомлений
            services.AddTransient<INotificationService, EmailService>();
            services.AddTransient<INotificationService, SmsService>();
            services.AddTransient<INotificationService, PushNotificationService>();
            //pегистрирую NotificationSender
            services.AddTransient<NotificationSender>();
            //pегистрирую главную форму
            services.AddTransient<MainForm>();
            var serviceProvider = services.BuildServiceProvider();
            //запуск
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(serviceProvider.GetService<MainForm>());
        }
    }
}