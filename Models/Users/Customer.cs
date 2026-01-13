using E_Commerce.Enums;

namespace E_Commerce.Models.Users
{
    // INHERITANCE: Customer IS-A User
    public class Customer : User
    {
        // Customer-specific properties
        public List<int> OrderHistory { get; private set; }
        public string ShippingAddress { get; set; }
        public string PhoneNumber { get; set; }

        // Constructor - calls base constructor
        public Customer(
            int id,
            string firstName,
            string lastName,
            string email,
            string password,
            string shippingAddress = null,
            string phoneNumber = null)
            : base(id, firstName, lastName, email, password)
        {
            OrderHistory = new List<int>();
            ShippingAddress = shippingAddress;
            PhoneNumber = phoneNumber;
        }

        // OVERRIDE: Regular customers have no discount
        public override decimal DiscountRate => 0.00m; // 0% discount

        // OVERRIDE: Return customer role
        public override UserRole Role => UserRole.Customer;

        // OVERRIDE: Display customer privileges
        public override void DisplayPrivileges()
        {
            Console.WriteLine($"\n=== Customer Privileges for {FullName} ===");
            Console.WriteLine("✓ Browse and purchase products");
            Console.WriteLine("✓ View order history");
            Console.WriteLine("✓ Standard shipping rates apply");
            Console.WriteLine("✓ Access to customer support");
            Console.WriteLine($"✓ Discount Rate: {DiscountRate * 100}%");
        }

        // OVERRIDE: Add customer-specific info
        public override string GetUserInfo()
        {
            string baseInfo = base.GetUserInfo();

            return baseInfo +
                   $"\nShipping Address: {ShippingAddress ?? "Not provided"}\n" +
                   $"Phone: {PhoneNumber ?? "Not provided"}\n" +
                   $"Total Orders: {OrderHistory.Count}";
        }

        // Customer-specific methods
        public void AddOrderToHistory(int orderId)
        {
            OrderHistory.Add(orderId);
            Console.WriteLine($"Order #{orderId} added to history for {FullName}");
        }

        public void UpdateShippingAddress(string newAddress)
        {
            if (string.IsNullOrWhiteSpace(newAddress))
                throw new ArgumentException("Shipping address cannot be empty");

            ShippingAddress = newAddress;
            Console.WriteLine($"Shipping address updated for {FullName}");
        }
    }
}
