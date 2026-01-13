namespace E_Commerce.Models.Notifications
{
    public class SmsNotification : INotificationSender
    {
        public async Task SendAsync(string recipient, string subject, string message)
        {
            Console.WriteLine($"\n📱 Sending SMS...");
            Console.WriteLine($"To: {recipient}");

            // SMS has character limit
            string smsMessage = message.Length > 160
                ? message.Substring(0, 157) + "..."
                : message;

            Console.WriteLine($"Message: {smsMessage}");

            await Task.Delay(300); // Simulate sending

            Console.WriteLine($"✓ SMS sent successfully");
        }

        public string GetNotificationType() => "SMS";
    }
}
