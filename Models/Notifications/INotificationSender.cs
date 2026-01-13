namespace E_Commerce.Models.Notifications
{
    // INTERFACE: Pure abstraction - just a contract
    // WHY: Multiple classes can implement this, allows polymorphism
    public interface INotificationSender
    {
        Task SendAsync(string recipient, string subject, string message);
        string GetNotificationType();
    }
}
