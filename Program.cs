using E_Commerce.Enums;
using E_Commerce.Models;
using E_Commerce.Models.Discounts;
using E_Commerce.Models.Payments;
using E_Commerce.Models.Products;
using E_Commerce.Models.Shipping;
using E_Commerce.Models.Users;

namespace ECommerceSystem
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     E-COMMERCE ORDER MANAGEMENT SYSTEM                 ║");
            Console.WriteLine("║     Demonstrating 4 OOP Pillars                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // ===== SCENARIO 1: Regular Customer Order =====
            Console.WriteLine("\n█ SCENARIO 1: Regular Customer with Mixed Products");
            Console.WriteLine("═══════════════════════════════════════════════════════\n");

            await RegularCustomerScenario();

            Console.WriteLine("\n\nPress any key to continue to Scenario 2...");
            Console.ReadKey();

            // ===== SCENARIO 2: Premium Customer Order =====
            Console.WriteLine("\n\n█ SCENARIO 2: Premium Customer with Benefits");
            Console.WriteLine("═══════════════════════════════════════════════════════\n");

            await PremiumCustomerScenario();

            Console.WriteLine("\n\nPress any key to continue to Scenario 3...");
            Console.ReadKey();

            // ===== SCENARIO 3: Polymorphism Demo =====
            Console.WriteLine("\n\n█ SCENARIO 3: Polymorphism Demonstration");
            Console.WriteLine("═══════════════════════════════════════════════════════\n");

            PolymorphismDemo();

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }

        static async Task RegularCustomerScenario()
        {
            // Create customer
            var customer = new Customer(
                1,
                "Jafar",
                "Sweiti",
                "jafar@example.com",
                "SecurePass123",
                "123 Main St, Hebron",
                "+972-59-390-8597"
            );

            customer.DisplayPrivileges();

            // Create products (POLYMORPHISM - different product types)
            var laptop = new PhysicalProduct(1, "Gaming Laptop", 1200m, 2.5m, "40x30x3 cm", 10);
            var ebook = new DigitalProduct(2, "C# Programming Guide", 29.99m, "http://download.com/ebook", 15, "PDF");
            var subscription = new SubscriptionProduct(
                3,
                "Premium Dev Tools",
                19.99m,
                BillingCycle.Monthly,
                30,
                new[] { "IntelliSense", "Code Analysis", "Cloud Storage" },
                trialDays: 7
            );

            // Create order
            var order = new Order(1001, customer, customer.ShippingAddress);

            // Add products
            order.AddProduct(laptop, 1);
            order.AddProduct(ebook, 1);
            order.AddProduct(subscription, 1);

            // Apply discount
            var discount = new PercentageDiscount(
                "SAVE20",
                "20% off all products",
                20m,
                DateTime.Now.AddDays(-1),
                DateTime.Now.AddDays(30),
                maxDiscountAmount: 100m
            );
            order.ApplyDiscount(discount);

            // Set payment (POLYMORPHISM - credit card)
            var payment = new CreditCardPayment(
                1,
                order.CalculateFinalTotal(),
                "4532123456789012",
                "Jafar Sweiti",
                "12/25",
                "123"
            );
            order.SetPaymentMethod(payment);

            // Set shipping (POLYMORPHISM - standard shipping)
            var shipping = new StandardShipping(1);
            order.SetShippingMethod(shipping);

            // Process order
            await order.ProcessOrderAsync();
        }

        static async Task PremiumCustomerScenario()
        {
            // Create premium customer
            var premiumCustomer = new PremiumCustomer(
                2,
                "Sara",
                "Ahmed",
                "sara@example.com",
                "SecurePass456",
                "456 Premium Ave, Nablus",
                "+972-59-111-2222",
                membershipLevel: 2 // Gold
            );

            premiumCustomer.DisplayPrivileges();

            // Create products
            var phone = new PhysicalProduct(4, "Smartphone", 800m, 0.3m, "15x7x1 cm", 25);
            var course = new DigitalProduct(5, "Full Stack Bootcamp", 199.99m, "http://courses.com/fullstack", 500, "Video");

            // Create order
            var order = new Order(1002, premiumCustomer, premiumCustomer.ShippingAddress);

            order.AddProduct(phone, 2);
            order.AddProduct(course, 1);

            // Set payment (POLYMORPHISM - PayPal)
            var payment = new PayPalPayment(
                2,
                order.CalculateFinalTotal(),
                "sara@example.com"
            );
            order.SetPaymentMethod(payment);

            // Set shipping (POLYMORPHISM - express shipping)
            var shipping = new ExpressShipping(2, requireSignature: true);
            order.SetShippingMethod(shipping);

            // Process order
            await order.ProcessOrderAsync();
        }

        static void PolymorphismDemo()
        {
            Console.WriteLine("--- POLYMORPHISM IN ACTION ---\n");

            // 1. Product Polymorphism
            Console.WriteLine("1️⃣  Product Polymorphism:");
            Product[] products = new Product[]
            {
                new PhysicalProduct(10, "Book", 25m, 0.5m, "20x15x2 cm", 50),
                new DigitalProduct(11, "Software", 99m, "http://download.com", 100, "EXE"),
                new SubscriptionProduct(12, "Netflix", 12.99m, BillingCycle.Monthly, 30, new[] {"HD", "4K"})
            };

            foreach (var product in products)
            {
                Console.WriteLine($"\n{product.Name}:");
                Console.WriteLine($"  Price: ${product.CalculateFinalPrice():F2}");
                Console.WriteLine($"  Requires Shipping: {product.RequiresShipping()}");
            }

            // 2. User Polymorphism
            Console.WriteLine("\n\n2️⃣  User Polymorphism:");
            User[] users = new User[]
            {
                new Customer(20, "John", "Doe", "john@test.com", "pass123"),
                new PremiumCustomer(21, "Jane", "Smith", "jane@test.com", "pass456", membershipLevel: 3),
                new Admin(22, "Admin", "User", "admin@test.com", "admin789", "IT")
            };

            foreach (var user in users)
            {
                Console.WriteLine($"\n{user.FullName}:");
                Console.WriteLine($"  Role: {user.Role}");
                Console.WriteLine($"  Discount Rate: {user.DiscountRate * 100}%");
            }

            // 3. Payment Polymorphism
            Console.WriteLine("\n\n3️⃣  Payment Polymorphism:");
            Payment[] payments = new Payment[]
            {
                new CreditCardPayment(30, 100m, "4532111111111111", "Test", "12/25", "123"),
                new PayPalPayment(31, 100m, "test@paypal.com"),
                new BankTransferPayment(32, 100m, "Bank of Palestine", "12345678", "PS12BANK00000012345678")
            };

            foreach (var payment in payments)
            {
                Console.WriteLine($"\n{payment.GetType().Name}:");
                Console.WriteLine($"  Processing Fee: ${payment.CalculateProcessingFee():F2}");
                Console.WriteLine($"  Total with Fee: ${payment.CalculateTotalWithFee():F2}");
            }
        }
    }
}