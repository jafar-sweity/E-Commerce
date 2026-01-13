using System.Text.RegularExpressions;

namespace E_Commerce.Models.Payments
{
    public class CreditCardPayment : Payment
    {
        // ENCAPSULATION: Card number is private, only last 4 digits stored
        private string _maskedCardNumber;

        // Credit card specific properties
        public string CardHolderName { get; private set; }
        public string ExpiryDate { get; private set; } // Format: MM/YY
        public string CardType { get; private set; } // Visa, MasterCard, etc.

        // Property: Only expose masked card number
        public string MaskedCardNumber => _maskedCardNumber;

        // Constructor
        public CreditCardPayment(
            int id,
            decimal amount,
            string cardNumber,
            string cardHolderName,
            string expiryDate,
            string cvv,
            string currency = "USD")
            : base(id, amount, currency)
        {
            // ENCAPSULATION: Never store full card number!
            // Only store last 4 digits
            if (cardNumber.Length >= 4)
            {
                string lastFour = cardNumber.Substring(cardNumber.Length - 4);
                _maskedCardNumber = $"****-****-****-{lastFour}";
            }

            CardHolderName = cardHolderName;
            ExpiryDate = expiryDate;
            CardType = DetermineCardType(cardNumber);

            // CVV is used for validation but NEVER stored
            // This is PCI compliance requirement
        }

        // OVERRIDE: Credit card processing fee is 2.9% + $0.30
        public override decimal ProcessingFeePercentage => 0.029m;

        // Additional fixed fee for credit cards
        private decimal FixedFee => 0.30m;

        // OVERRIDE: Calculate fee with fixed component
        public new decimal CalculateProcessingFee()
        {
            return (Amount * ProcessingFeePercentage) + FixedFee;
        }

        // OVERRIDE: Process credit card payment
        // POLYMORPHISM: Different from PayPal or Bank Transfer
        public override async Task<bool> ProcessAsync()
        {
            Console.WriteLine($"\n--- Processing Credit Card Payment ---");
            Console.WriteLine($"Card Type: {CardType}");
            Console.WriteLine($"Card Number: {MaskedCardNumber}");
            Console.WriteLine($"Amount: ${Amount:F2}");

            // Validate payment details
            if (!ValidatePaymentDetails())
            {
                UpdateStatus(Enums.PaymentStatus.Failed, "Validation failed");
                return false;
            }

            UpdateStatus(Enums.PaymentStatus.Processing);

            // Simulate credit card authorization
            Console.WriteLine("Contacting payment gateway...");
            await Task.Delay(1500); // Simulate network delay

            // Simulate random success/failure (90% success rate in real scenario)
            bool isAuthorized = true; // In real app, this comes from payment gateway

            if (isAuthorized)
            {
                Console.WriteLine("✓ Card authorized");

                // Simulate capture
                Console.WriteLine("Capturing funds...");
                await Task.Delay(1000);

                UpdateStatus(Enums.PaymentStatus.Completed);
                Console.WriteLine($"✓ Payment completed: ${Amount:F2}");
                Console.WriteLine($"  Transaction ID: {TransactionId}");
                return true;
            }
            else
            {
                UpdateStatus(Enums.PaymentStatus.Failed, "Card declined by issuer");
                return false;
            }
        }

        // OVERRIDE: Validate credit card details
        protected override bool ValidatePaymentDetails()
        {
            // Validate card holder name
            if (string.IsNullOrWhiteSpace(CardHolderName))
            {
                ErrorMessage = "Card holder name is required";
                return false;
            }

            // Validate expiry date format
            if (!Regex.IsMatch(ExpiryDate, @"^\d{2}/\d{2}$"))
            {
                ErrorMessage = "Invalid expiry date format. Use MM/YY";
                return false;
            }

            // Check if card is expired
            if (IsCardExpired())
            {
                ErrorMessage = "Card has expired";
                return false;
            }

            return true;
        }

        // OVERRIDE: Credit card specific refund
        public override async Task<bool> RefundAsync()
        {
            Console.WriteLine($"Processing credit card refund to {MaskedCardNumber}...");

            // Credit cards take 5-10 business days for refund
            Console.WriteLine("Note: Refund will appear on card statement in 5-10 business days");

            return await base.RefundAsync();
        }

        // OVERRIDE: Add credit card specific details
        public override string GetPaymentDetails()
        {
            string baseDetails = base.GetPaymentDetails();

            return baseDetails +
                   $"\n--- Credit Card Details ---\n" +
                   $"Card Type: {CardType}\n" +
                   $"Card Number: {MaskedCardNumber}\n" +
                   $"Card Holder: {CardHolderName}\n" +
                   $"Expiry: {ExpiryDate}";
        }

        // Helper methods
        private bool IsCardExpired()
        {
            try
            {
                string[] parts = ExpiryDate.Split('/');
                int month = int.Parse(parts[0]);
                int year = 2000 + int.Parse(parts[1]); // Convert YY to YYYY

                DateTime expiryDate = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
                return DateTime.Now > expiryDate;
            }
            catch
            {
                return true; // If parsing fails, consider it expired
            }
        }

        private string DetermineCardType(string cardNumber)
        {
            // Remove spaces and dashes
            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            // Visa: starts with 4
            if (cardNumber.StartsWith("4"))
                return "Visa";

            // MasterCard: starts with 51-55 or 2221-2720
            if (cardNumber.StartsWith("5") || cardNumber.StartsWith("2"))
                return "MasterCard";

            // American Express: starts with 34 or 37
            if (cardNumber.StartsWith("34") || cardNumber.StartsWith("37"))
                return "American Express";

            // Discover: starts with 6011 or 65
            if (cardNumber.StartsWith("6011") || cardNumber.StartsWith("65"))
                return "Discover";

            return "Unknown";
        }
    }
}
