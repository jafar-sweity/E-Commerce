namespace E_Commerce.Models.Shipping
{
    // INHERITANCE: InternationalShipping IS-A ShippingMethod
    public class InternationalShipping : ShippingMethod
    {
        // International shipping specific properties
        private const decimal BaseRate = 25.00m;
        private const decimal PerKgRate = 2.00m;

        public string CustomsDeclaration { get; private set; }
        public decimal CustomsFee { get; private set; }
        public bool RequiresCustomsClearance { get; private set; }

        // List of countries with different delivery zones
        private static readonly Dictionary<string, int> DeliveryZones = new()
        {
            { "CANADA", 1 },
            { "MEXICO", 1 },
            { "UK", 2 },
            { "GERMANY", 2 },
            { "FRANCE", 2 },
            { "JAPAN", 3 },
            { "AUSTRALIA", 3 },
            { "CHINA", 3 }
        };

        // Constructor
        public InternationalShipping(int id, string customsDeclaration)
            : base(id, "DHL") // International uses DHL
        {
            CustomsDeclaration = customsDeclaration
                ?? throw new ArgumentNullException(nameof(customsDeclaration));
            RequiresCustomsClearance = true;
        }

        // OVERRIDE: International shipping takes 10-15 business days
        public override int EstimatedDeliveryDays => 12; // Average

        // OVERRIDE: Calculate cost for international shipping
        // POLYMORPHISM: Most complex calculation - includes customs
        public override decimal CalculateShippingCost(decimal weight, string destinationCountry)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
            {
                throw new ArgumentException("Destination country is required");
            }

            destinationCountry = destinationCountry.ToUpper();

            // Check if country is in our delivery zones
            if (!DeliveryZones.ContainsKey(destinationCountry))
            {
                throw new InvalidOperationException($"International shipping not available to {destinationCountry}");
            }

            // Base cost calculation
            decimal baseCost = BaseRate + (weight * PerKgRate);

            // Zone-based multiplier
            int zone = DeliveryZones[destinationCountry];
            decimal zoneMultiplier = zone switch
            {
                1 => 1.0m,  // North America - no additional charge
                2 => 1.5m,  // Europe - 50% more
                3 => 2.0m,  // Asia/Pacific - 100% more
                _ => 1.0m
            };

            decimal zoneCost = baseCost * zoneMultiplier;

            // Calculate customs fee (10% of product value, estimated at $50 per kg)
            decimal estimatedProductValue = weight * 50; // $50 per kg estimate
            CustomsFee = estimatedProductValue * 0.10m;

            decimal totalCost = zoneCost + CustomsFee;

            Console.WriteLine($"\n--- International Shipping Cost Calculation ---");
            Console.WriteLine($"Destination: {destinationCountry} (Zone {zone})");
            Console.WriteLine($"Base Rate: ${BaseRate:F2}");
            Console.WriteLine($"Weight: {weight}kg × ${PerKgRate:F2}/kg = ${weight * PerKgRate:F2}");
            Console.WriteLine($"Zone Multiplier: {zoneMultiplier}x");
            Console.WriteLine($"Shipping Cost: ${zoneCost:F2}");
            Console.WriteLine($"Customs Fee: ${CustomsFee:F2}");
            Console.WriteLine($"Total Cost: ${totalCost:F2}");

            return totalCost;
        }

        // OVERRIDE: Available for specific countries only
        public override bool IsAvailableForDestination(string destinationCountry)
        {
            return DeliveryZones.ContainsKey(destinationCountry.ToUpper());
        }

        // OVERRIDE: International tracking with customs info
        public override string GetTrackingInfo()
        {
            string baseTracking = base.GetTrackingInfo();

            string customsStatus = RequiresCustomsClearance
                ? "⚠ Awaiting customs clearance"
                : "✓ Customs cleared";

            return baseTracking +
                   $"\n{customsStatus}\n" +
                   $"Customs Declaration: {CustomsDeclaration}";
        }

        // OVERRIDE: Mark as shipped with customs info
        public override void MarkAsShipped()
        {
            base.MarkAsShipped();

            Console.WriteLine($"⚠ Package requires customs clearance");
            Console.WriteLine($"   Customs Declaration: {CustomsDeclaration}");
            Console.WriteLine($"   Estimated Customs Fee: ${CustomsFee:F2}");
        }

        // OVERRIDE: International shipping specific details
        public override string GetShippingDetails()
        {
            string baseDetails = base.GetShippingDetails();

            return baseDetails +
                   $"\n--- International Shipping Details ---\n" +
                   $"Service Level: International\n" +
                   $"Delivery Time: 10-15 business days\n" +
                   $"Available: Selected countries\n" +
                   $"Base Rate: ${BaseRate:F2}\n" +
                   $"Per Kg Rate: ${PerKgRate:F2}\n" +
                   $"Customs Fee: ${CustomsFee:F2}\n" +
                   $"Customs Declaration: {CustomsDeclaration}\n" +
                   $"Requires Customs Clearance: {(RequiresCustomsClearance ? "Yes" : "No")}";
        }

        // International specific methods
        public void ClearCustoms()
        {
            if (!RequiresCustomsClearance)
            {
                Console.WriteLine("Package already cleared customs");
                return;
            }

            RequiresCustomsClearance = false;
            Console.WriteLine("✓ Package cleared customs");
            Console.WriteLine($"   Customs fee paid: ${CustomsFee:F2}");
        }

        public string GetCustomsDocumentation()
        {
            return $"=== Customs Documentation ===\n" +
                   $"Tracking Number: {TrackingNumber}\n" +
                   $"Declaration: {CustomsDeclaration}\n" +
                   $"Customs Fee: ${CustomsFee:F2}\n" +
                   $"Status: {(RequiresCustomsClearance ? "Pending Clearance" : "Cleared")}";
        }

        public List<string> GetAvailableCountries()
        {
            return new List<string>(DeliveryZones.Keys);
        }
    }
}
