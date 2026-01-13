namespace E_Commerce.Models.Products
{
    // INHERITANCE: PhysicalProduct IS-A Product
    // WHY: Inherits all common product features but adds physical-specific properties
    public class PhysicalProduct : Product
    {
        private int _stockQuantity;

        public decimal Weight { get; set; } // in kilograms
        public string Dimensions { get; set; } // e.g., "10x5x2 cm"  

        // Property with validation
        // WHY: Stock can never be negative
        public int StockQuantity
        {
            get => _stockQuantity;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Stock quantity cannot be negative");
                _stockQuantity = value;
            }
        }

        // Constructor - calls base constructor
        // WHY: Must initialize base class properties + physical-specific ones
        public PhysicalProduct(
            int id,
            string name,
            decimal price,
            decimal weight,
            string dimensions,
            int initialStock)
            : base(id, name, price, "Physical") // Call base constructor
        {
            Weight = weight;
            Dimensions = dimensions;
            StockQuantity = initialStock;
        }

        // Implementation of abstract method    
        public override decimal CalculateFinalPrice()
        {
            decimal finalPrice = Price;

            if (Weight > 10)
            {
                decimal heavyItemFee = 5.00m;
                finalPrice += heavyItemFee;
                Console.WriteLine($"Heavy item fee of ${heavyItemFee:F2} applied.");
            }

            // Business rule: Low stock items have premium pricing
            if (StockQuantity < 5 && StockQuantity > 0)
            {
                decimal lowStockPremium = Price * 0.05m; // 5% premium
                finalPrice += lowStockPremium;
                Console.WriteLine($"  → Low stock premium: ${lowStockPremium:F2}");
            }

            return finalPrice;
        }

        public override bool RequiresShipping()
        {
            return true; // Physical products always require shipping
        }

        public override string GetProductDetails()
        {
            return $"{base.GetProductDetails()}\n" +
                   $"Weight: {Weight} kg\n" +
                   $"Dimensions: {Dimensions}\n" +
                   $"Stock Quantity: {StockQuantity}";
        }

        public override bool IsAvailable()
        {
            return _stockQuantity > 0;
        }

        // specific method to manage stock

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity to add must be positive");
            StockQuantity += quantity;
            Console.WriteLine($"{quantity} units added to stock for {Name}. New stock: {StockQuantity}");
        }

        public bool RemoveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive");

            if (quantity > StockQuantity)
            {
                Console.WriteLine($"Insufficient stock for {Name}. Available: {StockQuantity}");
                return false;
            }

            StockQuantity -= quantity;
            Console.WriteLine($"Stock reduced for {Name}: {StockQuantity} units remaining");
            return true;
        }

        public decimal CalculateShippingWeight()
        {
            // Could include packaging weight
            decimal packagingWeight = 0.5m; // 0.5kg for packaging
            return Weight + packagingWeight;
        }
    }
}
