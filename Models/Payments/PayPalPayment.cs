namespace E_Commerce.Models.Payments
{
    public class PayPalPayment : Payment
    {
        // PayPal specific properties
        public string PayPalEmail { get; private set; }
        public string PayPalTransactionId { get; private set; }
        public string PayPalAuthorizationId { get; private set; }

        // Constructor
        public PayPalPayment(
            int id,
            decimal amount,
            string paypalEmail,
            string currency = "USD")
            : base(id, amount, currency)
        {
            if (string.IsNullOrWhiteSpace(paypalEmail) || !paypalEmail.Contains("@"))
                throw new ArgumentException("Valid PayPal email is required");

            PayPalEmail = paypalEmail;
        }

        // OVERRIDE: PayPal processing fee is 3.49% + $0.49
        public override decimal ProcessingFeePercentage => 0.0349m;

        private decimal FixedFee => 0.49m;

        // OVERRIDE: Calculate fee with fixed component
        public new decimal CalculateProcessingFee()
        {
            return (Amount * ProcessingFeePercentage) + FixedFee;
        }

        // OVERRIDE: Process PayPal payment
        // POLYMORPHISM: Different from Credit Card processing
        public override async Task<bool> ProcessAsync()
        {
            Console.WriteLine($"\n--- Processing PayPal Payment ---");
            Console.WriteLine($"PayPal Email: {PayPalEmail}");
            Console.WriteLine($"Amount: ${Amount:F2}");

            // Validate
            if (!ValidatePaymentDetails())
            {
                UpdateStatus(Enums.PaymentStatus.Failed, "Validation failed");
                return false;
            }

            UpdateStatus(Enums.PaymentStatus.Processing);

            // Step 1: Create PayPal payment
            Console.WriteLine("Creating PayPal payment...");
            await Task.Delay(1000);
            PayPalTransactionId = $"PAYPAL-{Guid.NewGuid().ToString().Substring(0, 12).ToUpper()}";

            // Step 2: User redirected to PayPal for authorization (simulated)
            Console.WriteLine("Redirecting to PayPal for authorization...");
            await Task.Delay(2000);

            // Step 3: User authorizes payment (simulated)
            Console.WriteLine("User authorizing payment on PayPal...");
            await Task.Delay(1500);
            PayPalAuthorizationId = $"AUTH-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            // Step 4: Execute payment
            Console.WriteLine("Executing PayPal payment...");
            await Task.Delay(1000);

            UpdateStatus(Enums.PaymentStatus.Completed);
            Console.WriteLine($"✓ PayPal payment completed: ${Amount:F2}");
            Console.WriteLine($"  PayPal Transaction ID: {PayPalTransactionId}");
            Console.WriteLine($"  Authorization ID: {PayPalAuthorizationId}");

            return true;
        }

        // OVERRIDE: Validate PayPal details
        protected override bool ValidatePaymentDetails()
        {
            if (string.IsNullOrWhiteSpace(PayPalEmail))
            {
                ErrorMessage = "PayPal email is required";
                return false;
            }

            if (!PayPalEmail.Contains("@"))
            {
                ErrorMessage = "Invalid PayPal email format";
                return false;
            }

            return true;
        }

        // OVERRIDE: PayPal specific refund
        public override async Task<bool> RefundAsync()
        {
            Console.WriteLine($"Processing PayPal refund to {PayPalEmail}...");
            Console.WriteLine($"PayPal Transaction ID: {PayPalTransactionId}");
            // PayPal refunds are instant
            Console.WriteLine("Note: PayPal refunds are processed instantly");

            return await base.RefundAsync();
        }

        // OVERRIDE: Add PayPal specific details
        public override string GetPaymentDetails()
        {
            string baseDetails = base.GetPaymentDetails();

            return baseDetails +
                   $"\n--- PayPal Details ---\n" +
                   $"PayPal Email: {PayPalEmail}\n" +
                   $"PayPal Transaction ID: {PayPalTransactionId}\n" +
                   $"Authorization ID: {PayPalAuthorizationId}";
        }

        // PayPal specific method
        public void SendPayPalReceipt()
        {
            Console.WriteLine($"Sending PayPal receipt to {PayPalEmail}...");
            Console.WriteLine("✓ Receipt sent via PayPal");
        }
    }
}
