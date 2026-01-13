namespace E_Commerce.Models.Shipping
{
    // INHERITANCE: StandardShipping IS-A ShippingMethod

    public class StandardShipping : ShippingMethod
    {
        // Standard shipping specific properties
        private const decimal BaseRate = 5.00m;
        private const decimal PerKgRate = 0.50m;

        // Constructor

        public StandardShipping(int id)
        : base(id, "USPS") // Standard uses USPS
        {
        }

        // OVERRIDE: Standard shipping takes 5-7 business days
        public override int EstimatedDeliveryDays => 6;

        // OVERRIDE: Calculate cost for standard shipping
        // POLYMORPHISM: Different from express or international
        public override decimal CalculateShippingCost(decimal weight, string destinationCountry)
        {
            // Standard shipping only available domestically
            if (destinationCountry.ToUpper() != "USA")
            {
                throw new InvalidOperationException("Standard shipping only available within USA");
            }

            // Base rate + weight-based fee
            decimal cost = BaseRate + (weight * PerKgRate);

            Console.WriteLine($"\n--- Standard Shipping Cost Calculation ---");
            Console.WriteLine($"Base Rate: ${BaseRate:F2}");
            Console.WriteLine($"Weight: {weight}kg × ${PerKgRate:F2}/kg = ${weight * PerKgRate:F2}");
            Console.WriteLine($"Total Shipping Cost: ${cost:F2}");

            return cost;
        }

        // OVERRIDE: Only available for domestic shipping
        public override bool IsAvailableForDestination(string destinationCountry)
        {
            return destinationCountry.ToUpper() == "USA";
        }

        // OVERRIDE: Add standard shipping specific details
        public override string GetShippingDetails()
        {
            string baseDetails = base.GetShippingDetails();

            return baseDetails +
                   $"\n--- Standard Shipping Details ---\n" +
                   $"Service Level: Economy\n" +
                   $"Delivery Time: 5-7 business days\n" +
                   $"Available: Domestic only (USA)\n" +
                   $"Base Rate: ${BaseRate:F2}\n" +
                   $"Per Kg Rate: ${PerKgRate:F2}";
        }
    }
}
