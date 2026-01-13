namespace E_Commerce.Models.Notifications
{
    public class EmailNotification : INotificationSender
    {
        private string _smtpServer;
        private int _smtpPort;

        public EmailNotification(string smtpServer = "smtp.gmail.com", int smtpPort = 587)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
        }

        public async Task SendAsync(string recipient, string subject, string message)
        {
            Console.WriteLine($"\n📧 Sending Email...");
            Console.WriteLine($"To: {recipient}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {message}");

            await Task.Delay(500); // Simulate sending

            Console.WriteLine($"✓ Email sent successfully");
        }

        public string GetNotificationType() => "Email";
    }
}
