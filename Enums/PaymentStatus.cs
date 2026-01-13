namespace E_Commerce.Enums
{
    public enum PaymentStatus
    {
        Pending,      // Waiting for payment
        Processing,   // Payment is being processed
        Completed,    // Payment successful
        Failed,       // Payment failed
        Refunded      // Payment was refunded
    }
}
