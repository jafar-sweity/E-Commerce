namespace E_Commerce.Models.Notifications
{
    public class PushNotification : INotificationSender
    {
        public async Task SendAsync(string recipient, string subject, string message)
        {
            Console.WriteLine($"\n🔔 Sending Push Notification...");
            Console.WriteLine($"Device Token: {recipient}");
            Console.WriteLine($"Title: {subject}");
            Console.WriteLine($"Body: {message}");

            await Task.Delay(200); // Simulate sending

            Console.WriteLine($"✓ Push notification sent successfully");
        }

        public string GetNotificationType() => "Push";
    }
}
