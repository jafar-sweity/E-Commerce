namespace E_Commerce.Models.Payments
{
    public class BankTransferPayment : Payment
    {
        // ENCAPSULATION: Account number is encrypted/masked
        private string _maskedAccountNumber;

        // Bank transfer specific properties
        public string BankName { get; private set; }
        public string IBAN { get; private set; }
        public string SWIFT { get; private set; }
        public string ReferenceNumber { get; private set; }
        public int EstimatedProcessingDays { get; private set; }

        public string MaskedAccountNumber => _maskedAccountNumber;

        // Constructor
        public BankTransferPayment(
            int id,
            decimal amount,
            string bankName,
            string accountNumber,
            string iban,
            string swift = null,
            string currency = "USD")
            : base(id, amount, currency)
        {
            BankName = bankName ?? throw new ArgumentNullException(nameof(bankName));
            IBAN = iban;
            SWIFT = swift;
            EstimatedProcessingDays = 3; // Default 3 business days

            // ENCAPSULATION: Mask account number (show last 4 digits)
            if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length >= 4)
            {
                string lastFour = accountNumber.Substring(accountNumber.Length - 4);
                _maskedAccountNumber = $"****{lastFour}";
            }

            // Generate unique reference number for tracking
            ReferenceNumber = GenerateReferenceNumber();
        }

        // OVERRIDE: Bank transfer has fixed fee (not percentage)
        public override decimal ProcessingFeePercentage => 0.00m;

        // Fixed fee for bank transfers
        private decimal FixedFee => 5.00m;

        // OVERRIDE: Calculate fee (fixed amount)
        public new decimal CalculateProcessingFee()
        {
            return FixedFee;
        }

        // OVERRIDE: Process bank transfer
        // POLYMORPHISM: Completely different from card/PayPal processing
        public override async Task<bool> ProcessAsync()
        {
            Console.WriteLine($"\n--- Processing Bank Transfer ---");
            Console.WriteLine($"Bank: {BankName}");
            Console.WriteLine($"Account: {MaskedAccountNumber}");
            Console.WriteLine($"IBAN: {IBAN}");
            Console.WriteLine($"Amount: ${Amount:F2}");
            Console.WriteLine($"Reference Number: {ReferenceNumber}");

            // Validate
            if (!ValidatePaymentDetails())
            {
                UpdateStatus(Enums.PaymentStatus.Failed, "Validation failed");
                return false;
            }

            UpdateStatus(Enums.PaymentStatus.Processing);

            // Bank transfers are not instant - they're pending
            Console.WriteLine($"\nBank transfer initiated...");
            Console.WriteLine($"⚠ Manual verification required");
            Console.WriteLine($"⚠ Estimated processing time: {EstimatedProcessingDays} business days");
            Console.WriteLine($"⚠ Please use reference number '{ReferenceNumber}' for your transfer");

            // Simulate bank processing delay
            await Task.Delay(2000);

            // Bank transfers stay in Processing status until manually confirmed
            Console.WriteLine($"\n✓ Bank transfer request created");
            Console.WriteLine($"  Status: Pending verification");
            Console.WriteLine($"  You will receive confirmation email once payment is received");

            // In real system, this would stay "Processing" until admin confirms receipt
            // For demo purposes, we'll mark it as completed
            UpdateStatus(Enums.PaymentStatus.Completed);

            return true;
        }

        // OVERRIDE: Validate bank transfer details
        protected override bool ValidatePaymentDetails()
        {
            if (string.IsNullOrWhiteSpace(BankName))
            {
                ErrorMessage = "Bank name is required";
                return false;
            }

            if (string.IsNullOrWhiteSpace(IBAN))
            {
                ErrorMessage = "IBAN is required";
                return false;
            }

            // Validate IBAN format (basic check)
            if (IBAN.Length < 15)
            {
                ErrorMessage = "Invalid IBAN format";
                return false;
            }

            return true;
        }

        // OVERRIDE: Bank transfer refund
        public override async Task<bool> RefundAsync()
        {
            Console.WriteLine($"Processing bank transfer refund...");
            Console.WriteLine($"Bank: {BankName}");
            Console.WriteLine($"Account: {MaskedAccountNumber}");
            Console.WriteLine($"Reference: {ReferenceNumber}");

            // Bank transfer refunds take longer
            Console.WriteLine($"Note: Refund will be processed in {EstimatedProcessingDays} business days");

            return await base.RefundAsync();
        }

        // OVERRIDE: Add bank transfer specific details
        public override string GetPaymentDetails()
        {
            string baseDetails = base.GetPaymentDetails();

            return baseDetails +
                   $"\n--- Bank Transfer Details ---\n" +
                   $"Bank Name: {BankName}\n" +
                   $"Account Number: {MaskedAccountNumber}\n" +
                   $"IBAN: {IBAN}\n" +
                   $"SWIFT: {SWIFT ?? "N/A"}\n" +
                   $"Reference Number: {ReferenceNumber}\n" +
                   $"Processing Time: {EstimatedProcessingDays} business days";
        }

        // Bank transfer specific methods
        private string GenerateReferenceNumber()
        {
            return $"BT-{DateTime.Now:yyyyMMdd}-{Id:D6}";
        }

        public void MarkAsVerified()
        {
            if (Status != Enums.PaymentStatus.Processing)
            {
                Console.WriteLine("Payment is not in processing status");
                return;
            }

            UpdateStatus(Enums.PaymentStatus.Completed);
            Console.WriteLine($"✓ Bank transfer verified and completed");
            Console.WriteLine($"  Reference: {ReferenceNumber}");
        }

        public string GetBankTransferInstructions()
        {
            return $"=== Bank Transfer Instructions ===\n" +
                   $"Bank Name: {BankName}\n" +
                   $"IBAN: {IBAN}\n" +
                   $"SWIFT: {SWIFT}\n" +
                   $"Amount: ${Amount:F2} {Currency}\n" +
                   $"Reference Number: {ReferenceNumber}\n" +
                   $"\n⚠ IMPORTANT: Please include the reference number '{ReferenceNumber}' in your transfer\n" +
                   $"Processing time: {EstimatedProcessingDays} business days";
        }
    }
}
