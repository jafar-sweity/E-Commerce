namespace E_Commerce.Models.Products
{
    // The Abstract class cant be instantiated directly 
    // why : All products share common properties like Name and Price but have different behaviors
    public abstract class Product
    {
        // Encapsulation: Private fields with public properties
        // becuase we want to control access to these fields    
        private string _name;
        private decimal _price;

        // Auto-implemented properties with private setters
        // WHY: Can only be set through constructor or internal methods
        public int Id { get; private set; }
        public string Category { get; protected set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; private set; }

        // Property with validation logic
        // WHY: Price can never be negative - business rule enforcement
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty");
                _name = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative");
                _price = value;
            }
        }

        // Protected constructor - can only be called by derived classes
        // WHY: Forces derived classes to provide essential information
        protected Product(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;  // Uses property setter for validation
            Price = price; // Uses property setter for validation
            Category = category;
            CreatedAt = DateTime.Now;
        }

        // Abstract method - must be implemented by derived classes

        public abstract decimal CalculateFinalPrice();

        public abstract bool RequiresShipping();

        public virtual string GetProductDetails()
        {
            return $"[{Category}] {Name} - ${Price:F2}\n" +
                   $"Description: {Description}\n" +
                   $"Created: {CreatedAt:yyyy-MM-dd}";
        }

        // VIRTUAL METHOD: Can be overridden for product-specific validation
        public virtual bool IsAvailable()
        {
            return true; // Default: all products are available
        }

        // Common method - shared by all products
        public void UpdatePrice(decimal newPrice)
        {
            // Uses property setter which includes validation
            Price = newPrice;
            Console.WriteLine($"Price updated for {Name}: ${newPrice:F2}");
        }

    }
}
