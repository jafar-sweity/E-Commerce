namespace E_Commerce.Enums
{
    public enum OrderStatus
    {
        Pending,      // Order created, not yet processed
        Processing,   // Payment confirmed, preparing items
        Shipped,      // Package sent to customer
        Delivered,    // Customer received the order
        Cancelled,    // Order was cancelled
        Refunded      // Payment was refunded
    }
}
