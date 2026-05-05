using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationApp.Interfaces;
namespace NotificationApp
{
    public partial class MainForm : Form
    {
        //поля для зависимостей
        private readonly IEnumerable<INotificationService> _services;
        private readonly ILogger<MainForm> _logger;
        private readonly IServiceProvider _serviceProvider;
        //конструктор с внедрением зависимостей 
        public MainForm(IEnumerable<INotificationService> services, ILogger<MainForm> logger, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.ActiveControl = null;
            _services = services;
            _logger = logger;
            _serviceProvider = serviceProvider;
            //заполняю comboBox вариантами
            cmbChannel.Items.Add("Email");
            cmbChannel.Items.Add("SMS");
            cmbChannel.Items.Add("Push");
            cmbChannel.SelectedIndex = 0;//первый по умолчанию
        }
        // метод для добавления логов в ListBox
        private void LogToUI(string text)
        {
            string logEntry = DateTime.Now.ToString("dddd, dd MMMM yyyy, HH:mm:ss") + " | " + text;
            //пишется на экран листбокса
            lstLog.Items.Add(logEntry);
            lstLog.SelectedIndex = lstLog.Items.Count - 1;
            // пишется в файл 
            System.IO.File.AppendAllText("log.txt", logEntry + Environment.NewLine);
        }
        //обработчик нажатия кнопки "Отправить"
        private void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();
            const string placeholderText = "Введите текст уведомления";
            // 1. проверка на пустое сообщение
            if (string.IsNullOrEmpty(message) || message == placeholderText)
            {
                MessageBox.Show("Введите текст сообщения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LogToUI("ОШИБКА: Попытка отправить пустое сообщение или подсказку");
                _logger.LogError("Пользователь не ввёл реальное сообщение");
                return; //прерываю выполнение, дальше код не пойдёт
            }
            //пасхалка
            if (message == "макс" || message == "Макс" || message == "МАКС")
            {
                MessageBox.Show("Поздравляем! Вам разрешен доступ к холодильнику!",
                               "СЕКРЕТНЫЙ ДОСТУП",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                LogToUI("ПАСХАЛКА: Активирован доступ к холодильнику!");
                _logger.LogInformation("Пользователь ввёл секретное слово 'макс'");
                return;
            }
            // 2. поиск выбранного сервиса
            string selectedChannel = cmbChannel.SelectedItem.ToString();
            INotificationService selectedService = null;
            foreach (var service in _services)
            {
                if (service.ServiceName == selectedChannel)
                {
                    selectedService = service;
                    break;
                }
            }
            if (selectedService == null)
            {
                MessageBox.Show("Выбранный сервис не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 3. отправка с обработкой ошибок
            try
            {
                LogToUI($"Начало отправки через {selectedChannel}: {message}");
                _logger.LogInformation($"Попытка отправки через {selectedChannel}");
                // создаю логгер и отправщика для конкретного сервиса
                var senderLogger = _serviceProvider.GetService<ILogger<NotificationSender>>();
                var notificationSender = new NotificationSender(selectedService, senderLogger);
                // вызываю метод отправки
                notificationSender.SendNotification(message);
                LogToUI($"Успешно отправлено через {selectedChannel}");
                _logger.LogInformation($"Успешная отправка через {selectedChannel}");
                MessageBox.Show("Уведомление успешно отправлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // перехватываю ошибку, логирую и показываю пользователю
                LogToUI($"ОШИБКА: {ex.Message}");
                _logger.LogError($"Ошибка при отправке: {ex.Message}");
                MessageBox.Show($"Ошибка при отправке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtMessage_Enter(object sender, EventArgs e)
        {
            if (txtMessage.Text == "Введите текст уведомления")
            {
                txtMessage.Text = string.Empty;
                txtMessage.ForeColor = System.Drawing.Color.Black;
            }
        }
        private void txtMessage_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                txtMessage.Text = "Введите текст уведомления";
                txtMessage.ForeColor = System.Drawing.Color.Gray;
            }
        }
    }
}