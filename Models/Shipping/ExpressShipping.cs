namespace E_Commerce.Models.Shipping
{
    // INHERITANCE: ExpressShipping IS-A ShippingMethod
    public class ExpressShipping : ShippingMethod
    {
        // Express shipping specific properties
        private const decimal BaseRate = 15.00m;
        private const decimal PerKgRate = 1.00m;
        private const decimal PriorityHandlingFee = 5.00m;

        public bool RequireSignature { get; set; }

        // Constructor
        public ExpressShipping(int id, bool requireSignature = false)
            : base(id, "FedEx") // Express uses FedEx
        {
            RequireSignature = requireSignature;
        }

        // OVERRIDE: Express shipping takes 1-2 business days
        public override int EstimatedDeliveryDays => 2; // Maximum 2 days

        // OVERRIDE: Calculate cost for express shipping
        // POLYMORPHISM: Higher rates than standard, faster delivery
        public override decimal CalculateShippingCost(decimal weight, string destinationCountry)
        {
            // Express shipping only available domestically
            if (destinationCountry.ToUpper() != "USA")
            {
                throw new InvalidOperationException("Express shipping only available within USA");
            }

            // Base rate + weight-based fee + priority handling
            decimal cost = BaseRate + (weight * PerKgRate) + PriorityHandlingFee;

            // Additional fee for signature requirement
            if (RequireSignature)
            {
                decimal signatureFee = 3.00m;
                cost += signatureFee;
            }

            Console.WriteLine($"\n--- Express Shipping Cost Calculation ---");
            Console.WriteLine($"Base Rate: ${BaseRate:F2}");
            Console.WriteLine($"Weight: {weight}kg × ${PerKgRate:F2}/kg = ${weight * PerKgRate:F2}");
            Console.WriteLine($"Priority Handling: ${PriorityHandlingFee:F2}");

            if (RequireSignature)
            {
                Console.WriteLine($"Signature Required: $3.00");
            }

            Console.WriteLine($"Total Shipping Cost: ${cost:F2}");

            return cost;
        }

        // OVERRIDE: Only available for domestic shipping
        public override bool IsAvailableForDestination(string destinationCountry)
        {
            return destinationCountry.ToUpper() == "USA";
        }

        // OVERRIDE: Express shipping with priority tracking
        public override string GetTrackingInfo()
        {
            string baseTracking = base.GetTrackingInfo();

            return baseTracking +
                   $"\n✓ Real-time tracking available\n" +
                   $"✓ SMS notifications enabled\n" +
                   $"✓ Priority handling";
        }

        // OVERRIDE: Express shipping specific details
        public override string GetShippingDetails()
        {
            string baseDetails = base.GetShippingDetails();

            return baseDetails +
                   $"\n--- Express Shipping Details ---\n" +
                   $"Service Level: Express\n" +
                   $"Delivery Time: 1-2 business days\n" +
                   $"Available: Domestic only (USA)\n" +
                   $"Base Rate: ${BaseRate:F2}\n" +
                   $"Per Kg Rate: ${PerKgRate:F2}\n" +
                   $"Priority Handling: ${PriorityHandlingFee:F2}\n" +
                   $"Signature Required: {(RequireSignature ? "Yes (+$3.00)" : "No")}";
        }

        // Express specific method
        public void SchedulePickup(DateTime pickupTime)
        {
            Console.WriteLine($"Express pickup scheduled for {pickupTime:yyyy-MM-dd HH:mm}");
        }
    }
}
