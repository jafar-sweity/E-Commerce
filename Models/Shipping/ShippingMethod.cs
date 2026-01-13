namespace E_Commerce.Models.Shipping
{
    // ABSTRACT CLASS: Base for all shipping methods
    // WHY: All shipping methods calculate cost differently based on weight/distance
    public abstract class ShippingMethod
    {

        // Properties
        public int Id { get; private set; }
        public string Carrier { get; protected set; }
        public string TrackingNumber { get; protected set; }
        public DateTime? ShippedDate { get; protected set; }
        public DateTime? EstimatedDeliveryDate { get; protected set; }

        // ABSTRACT PROPERTY: Each shipping method has different delivery time
        public abstract int EstimatedDeliveryDays { get; }

        // Protected constructor
        protected ShippingMethod(int id, string carrier)
        {
            Id = id;
            Carrier = carrier ?? throw new ArgumentNullException(nameof(carrier));
        }

        // ABSTRACT METHOD: Each shipping method calculates cost differently
        // POLYMORPHISM: Same signature, different calculation logic
        public abstract decimal CalculateShippingCost(decimal weight, string destinationCountry);

        // ABSTRACT METHOD: Different availability based on destination
        public abstract bool IsAvailableForDestination(string destinationCountry);

        // VIRTUAL METHOD: Can be overridden for specific tracking
        public virtual string GetTrackingInfo()
        {
            if (string.IsNullOrEmpty(TrackingNumber))
                return "Tracking number not yet assigned";

            return $"Tracking Number: {TrackingNumber}\n" +
                   $"Carrier: {Carrier}\n" +
                   $"Shipped Date: {ShippedDate?.ToString("yyyy-MM-dd") ?? "Not shipped"}\n" +
                   $"Estimated Delivery: {EstimatedDeliveryDate?.ToString("yyyy-MM-dd") ?? "TBD"}";
        }

        // Common method: Generate tracking number 
        public void GenerateTrackingNumber()
        {
            TrackingNumber = $"{Carrier.ToUpper().Substring(0, 3)}{DateTime.Now:yyyyMMddHHmmss}{Id:D4}";
            Console.WriteLine($"Tracking number generated: {TrackingNumber}");
        }

        // Common method: Mark as shipped
        public virtual void MarkAsShipped()
        {
            if (string.IsNullOrEmpty(TrackingNumber))
            {
                GenerateTrackingNumber();
            }

            ShippedDate = DateTime.Now;
            EstimatedDeliveryDate = ShippedDate.Value.AddDays(EstimatedDeliveryDays);

            Console.WriteLine($"Package shipped via {Carrier}");
            Console.WriteLine($"Estimated delivery: {EstimatedDeliveryDate.Value:yyyy-MM-dd}");
        }

        // VIRTUAL METHOD: Shipping details
        public virtual string GetShippingDetails()
        {
            return $"Shipping Method: {GetType().Name}\n" +
                   $"Carrier: {Carrier}\n" +
                   $"Estimated Delivery: {EstimatedDeliveryDays} business days\n" +
                   GetTrackingInfo();
        }
    }
}

