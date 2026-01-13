using E_Commerce.Enums;

namespace E_Commerce.Models.Payments
{
    public abstract class Payment
    {
        // ENCAPSULATION: Private backing fields
        private decimal _amount;

        // Properties
        public int Id { get; private set; }
        public string TransactionId { get; protected set; }
        public DateTime PaymentDate { get; private set; }
        public PaymentStatus Status { get; protected set; }
        public string Currency { get; private set; }
        public string ErrorMessage { get; protected set; }

        // Property with validation
        public decimal Amount
        {
            get => _amount;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Payment amount must be greater than zero");
                _amount = value;
            }
        }

        // ABSTRACT PROPERTY: Each payment method has different processing fee
        public abstract decimal ProcessingFeePercentage { get; }

        // Protected constructor
        protected Payment(int id, decimal amount, string currency = "USD")
        {
            Id = id;
            Amount = amount; // Uses property setter with validation
            Currency = currency;
            PaymentDate = DateTime.Now;
            Status = PaymentStatus.Pending;
            TransactionId = GenerateTransactionId();
        }

        // ABSTRACT METHOD: Each payment method processes differently
        // POLYMORPHISM: Same signature, different implementation
        public abstract Task<bool> ProcessAsync();

        // ABSTRACT METHOD: Each payment method validates differently
        protected abstract bool ValidatePaymentDetails();

        // VIRTUAL METHOD: Can be overridden for specific refund logic
        public virtual async Task<bool> RefundAsync()
        {
            if (Status != PaymentStatus.Completed)
            {
                ErrorMessage = "Can only refund completed payments";
                return false;
            }

            Console.WriteLine($"Processing refund for transaction {TransactionId}...");

            // Simulate refund processing
            await Task.Delay(1000);

            Status = PaymentStatus.Refunded;
            Console.WriteLine($"Refund completed: ${Amount:F2} {Currency}");
            return true;
        }

        // Common method: Calculate processing fee
        public decimal CalculateProcessingFee()
        {
            return Amount * ProcessingFeePercentage;
        }

        // Common method: Calculate total amount including fee
        public decimal CalculateTotalWithFee()
        {
            return Amount + CalculateProcessingFee();
        }

        // Helper method: Generate transaction ID
        private string GenerateTransactionId()
        {
            return $"TXN-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }

        // VIRTUAL METHOD: Get payment details
        public virtual string GetPaymentDetails()
        {
            return $"Transaction ID: {TransactionId}\n" +
                   $"Amount: ${Amount:F2} {Currency}\n" +
                   $"Processing Fee: ${CalculateProcessingFee():F2}\n" +
                   $"Total: ${CalculateTotalWithFee():F2}\n" +
                   $"Status: {Status}\n" +
                   $"Date: {PaymentDate:yyyy-MM-dd HH:mm:ss}";
        }

        // Protected helper: Update status
        protected void UpdateStatus(PaymentStatus newStatus, string errorMessage = null)
        {
            Status = newStatus;
            ErrorMessage = errorMessage;

            if (newStatus == PaymentStatus.Failed)
            {
                Console.WriteLine($"Payment failed: {errorMessage}");
            }
        }
    }
}
