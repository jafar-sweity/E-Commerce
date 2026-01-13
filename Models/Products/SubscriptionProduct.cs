using E_Commerce.Enums;

namespace E_Commerce.Models.Products
{
    public class SubscriptionProduct : Product
    {
        // Subscription specific properties
        public BillingCycle BillingCycle { get; private set; }
        public int AccessDurationInDays { get; private set; }
        public bool AutoRenew { get; set; }
        public DateTime? TrialEndDate { get; private set; }

        // Features included in subscription
        public string[] IncludedFeatures { get; private set; }

        public SubscriptionProduct(
        int id,
        string name,
        decimal monthlyPrice, // Base price is monthly
        BillingCycle BillingCycle,
        int accessDurationInDays,
        string[] includedFeatures,
        int trialDays = 0)
        : base(id, name, monthlyPrice, "Subscription")
        {
            this.BillingCycle = BillingCycle;
            AccessDurationInDays = accessDurationInDays;
            IncludedFeatures = includedFeatures ?? new string[0];
            AutoRenew = true; // Default to auto-renew

            // Set trial period if applicable
            if (trialDays > 0)
            {
                TrialEndDate = DateTime.Now.AddDays(trialDays);
            }
        }

        // OVERRIDE: Calculate price based on billing cycle
        // POLYMORPHISM: Completely different logic from other products
        public override decimal CalculateFinalPrice()
        {
            decimal finalPrice = Price; // Monthly price

            // Apply billing cycle multiplier with discount
            switch (BillingCycle)
            {
                case BillingCycle.Monthly:
                    // No change - already monthly price
                    break;

                case BillingCycle.Quarterly:
                    // 3 months with 5% discount
                    finalPrice = Price * 3 * 0.95m;
                    Console.WriteLine($"  → Quarterly billing discount: 5%");
                    break;

                case BillingCycle.Yearly:
                    // 12 months with 15% discount
                    finalPrice = Price * 12 * 0.85m;
                    Console.WriteLine($"  → Yearly billing discount: 15%");
                    break;
            }

            // Free trial period - no charge
            if (TrialEndDate.HasValue && DateTime.Now < TrialEndDate.Value)
            {
                Console.WriteLine($"  → Free trial active until {TrialEndDate.Value:yyyy-MM-dd}");
                return 0; // Free during trial
            }

            return finalPrice;
        }

        // OVERRIDE: Subscriptions don't require shipping
        public override bool RequiresShipping()
        {
            return false;
        }

        // OVERRIDE: Add subscription-specific details
        public override string GetProductDetails()
        {
            string baseDetails = base.GetProductDetails();

            string trialInfo = TrialEndDate.HasValue
                ? $"\nFree Trial Until: {TrialEndDate.Value:yyyy-MM-dd}"
                : "";

            string featuresInfo = "\nIncluded Features:\n  - " +
                                  string.Join("\n  - ", IncludedFeatures);

            return baseDetails +
                   $"\nBilling Cycle: {BillingCycle}" +
                   $"\nAccess Duration: {AccessDurationInDays} days" +
                   $"\nAuto-Renew: {(AutoRenew ? "Yes" : "No")}" +
                   trialInfo +
                   featuresInfo;
        }

        // OVERRIDE: Always available
        public override bool IsAvailable()
        {
            return true;
        }

        // Subscription specific methods
        public bool IsInTrialPeriod()
        {
            return TrialEndDate.HasValue && DateTime.Now < TrialEndDate.Value;
        }

        public void CancelAutoRenewal()
        {
            AutoRenew = false;
            Console.WriteLine($"Auto-renewal cancelled for {Name}");
        }

        public void EnableAutoRenewal()
        {
            AutoRenew = true;
            Console.WriteLine($"Auto-renewal enabled for {Name}");
        }

        public DateTime CalculateNextBillingDate(DateTime subscriptionStartDate)
        {
            return BillingCycle switch
            {
                BillingCycle.Monthly => subscriptionStartDate.AddMonths(1),
                BillingCycle.Quarterly => subscriptionStartDate.AddMonths(3),
                BillingCycle.Yearly => subscriptionStartDate.AddYears(1),
                _ => subscriptionStartDate.AddMonths(1)
            };
        }

        public decimal CalculateProRatedRefund(DateTime subscriptionStartDate, DateTime cancellationDate)
        {
            // Calculate unused days
            DateTime nextBillingDate = CalculateNextBillingDate(subscriptionStartDate);
            int totalDays = (nextBillingDate - subscriptionStartDate).Days;
            int unusedDays = (nextBillingDate - cancellationDate).Days;

            if (unusedDays <= 0) return 0;

            decimal paidAmount = CalculateFinalPrice();
            decimal refundAmount = (paidAmount / totalDays) * unusedDays;

            return refundAmount;
        }
    }
}
