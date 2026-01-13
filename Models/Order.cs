using E_Commerce.Enums;
using E_Commerce.Models.Discounts;
using E_Commerce.Models.Notifications;
using E_Commerce.Models.Payments;
using E_Commerce.Models.Products;
using E_Commerce.Models.Shipping;
using E_Commerce.Models.Users;

namespace E_Commerce.Models
{
    // This class demonstrates ALL 4 OOP pillars working together!
    public class Order
    {
        // ENCAPSULATION: Private fields
        private List<OrderItem> _orderItems;
        private List<Discount> _appliedDiscounts;
        private List<INotificationSender> _notificationSenders;

        // Properties
        public int OrderId { get; private set; }
        public User Customer { get; private set; }
        public DateTime OrderDate { get; private set; }
        public OrderStatus Status { get; private set; }

        // POLYMORPHISM: Can hold any payment type
        public Payment PaymentMethod { get; private set; }

        // POLYMORPHISM: Can hold any shipping type
        public ShippingMethod ShippingMethod { get; private set; }
        public string ShippingAddress { get; set; }

        // Read-only collections
        public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();
        public IReadOnlyList<Discount> AppliedDiscounts => _appliedDiscounts.AsReadOnly();

        // Constructor
        public Order(int orderId, User customer, string shippingAddress)
        {
            OrderId = orderId;
            Customer = customer ?? throw new ArgumentNullException(nameof(customer));
            ShippingAddress = shippingAddress;
            OrderDate = DateTime.Now;
            Status = OrderStatus.Pending;

            _orderItems = new List<OrderItem>();
            _appliedDiscounts = new List<Discount>();
            _notificationSenders = new List<INotificationSender>
            {
                new EmailNotification(),
                new SmsNotification()
            };
        }

        // Add product to order
        public void AddProduct(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive");

            // Check availability
            if (!product.IsAvailable())
            {
                Console.WriteLine($"❌ Product '{product.Name}' is not available");
                return;
            }

            // For physical products, check stock
            if (product is PhysicalProduct physicalProduct)
            {
                if (!physicalProduct.RemoveStock(quantity))
                {
                    return; // Insufficient stock
                }
            }

            _orderItems.Add(new OrderItem(product, quantity));
            Console.WriteLine($"✓ Added {quantity}x {product.Name} to order");
        }

        // Apply discount
        public void ApplyDiscount(Discount discount)
        {
            if (discount == null || !discount.IsValid())
            {
                Console.WriteLine("Invalid discount code");
                return;
            }

            _appliedDiscounts.Add(discount);
            Console.WriteLine($"✓ Discount '{discount.Code}' applied");
        }

        // Calculate subtotal (before discounts, tax, shipping)
        public decimal CalculateSubtotal()
        {
            return _orderItems.Sum(item => item.GetSubtotal());
        }

        // Calculate discount amount
        public decimal CalculateDiscountAmount()
        {
            decimal subtotal = CalculateSubtotal();
            decimal totalDiscount = 0;

            // Apply user discount (POLYMORPHISM - different for Customer vs PremiumCustomer)
            decimal userDiscount = subtotal * Customer.DiscountRate;
            totalDiscount += userDiscount;

            if (userDiscount > 0)
            {
                Console.WriteLine($"  User Discount ({Customer.Role}): ${userDiscount:F2}");
            }

            // Apply coupon discounts
            foreach (var discount in _appliedDiscounts)
            {
                decimal discountAmount = discount.CalculateDiscount(subtotal);
                totalDiscount += discountAmount;
                Console.WriteLine($"  Coupon '{discount.Code}': -${discountAmount:F2}");
            }

            return totalDiscount;
        }

        // Calculate tax
        public decimal CalculateTax()
        {
            decimal subtotal = CalculateSubtotal();
            decimal discounts = CalculateDiscountAmount();
            decimal taxableAmount = subtotal - discounts;

            decimal taxRate = 0.08m; // 8% tax
            return taxableAmount * taxRate;
        }

        // Calculate shipping cost
        public decimal CalculateShippingCost()
        {
            if (ShippingMethod == null)
                return 0;

            // Premium customers get free shipping
            if (Customer is PremiumCustomer premiumCustomer && premiumCustomer.IsFreeShippingEligible())
            {
                Console.WriteLine("  → FREE shipping (Premium Member)");
                return 0;
            }

            // Calculate total weight of physical products only
            decimal totalWeight = 0;
            foreach (var item in _orderItems)
            {
                // POLYMORPHISM: Only PhysicalProduct has weight
                if (item.Product is PhysicalProduct physicalProduct)
                {
                    totalWeight += physicalProduct.CalculateShippingWeight() * item.Quantity;
                }
            }

            if (totalWeight == 0)
            {
                Console.WriteLine("  → No shipping required (Digital/Subscription products only)");
                return 0;
            }

            // POLYMORPHISM: Different shipping methods calculate differently
            return ShippingMethod.CalculateShippingCost(totalWeight, "USA");
        }

        // Calculate final total
        public decimal CalculateFinalTotal()
        {
            decimal subtotal = CalculateSubtotal();
            decimal discounts = CalculateDiscountAmount();
            decimal tax = CalculateTax();
            decimal shipping = CalculateShippingCost();

            return subtotal - discounts + tax + shipping;
        }

        // Set payment method
        public void SetPaymentMethod(Payment payment)
        {
            PaymentMethod = payment ?? throw new ArgumentNullException(nameof(payment));
            Console.WriteLine($"✓ Payment method set: {payment.GetType().Name}");
        }

        // Set shipping method
        public void SetShippingMethod(ShippingMethod shipping)
        {
            // Check if any physical products need shipping
            bool hasPhysicalProducts = _orderItems.Any(item => item.Product.RequiresShipping());

            if (!hasPhysicalProducts)
            {
                Console.WriteLine("ℹ No shipping required for this order (digital products only)");
                return;
            }

            ShippingMethod = shipping ?? throw new ArgumentNullException(nameof(shipping));
            Console.WriteLine($"✓ Shipping method set: {shipping.GetType().Name}");
        }

        // Process the order
        public async Task<bool> ProcessOrderAsync()
        {
            Console.WriteLine($"\n{'=',60}");
            Console.WriteLine($"PROCESSING ORDER #{OrderId}");
            Console.WriteLine($"{'=',60}");

            if (_orderItems.Count == 0)
            {
                Console.WriteLine("❌ Cannot process empty order");
                return false;
            }

            // Display order summary
            DisplayOrderSummary();

            // Process payment (POLYMORPHISM - different for each payment type)
            Console.WriteLine($"\n--- Processing Payment ---");
            if (PaymentMethod == null)
            {
                Console.WriteLine("❌ No payment method selected");
                return false;
            }

            bool paymentSuccess = await PaymentMethod.ProcessAsync();

            if (!paymentSuccess)
            {
                Status = OrderStatus.Cancelled;
                Console.WriteLine("❌ Payment failed. Order cancelled.");
                await SendNotificationsAsync("Order Failed", "Your payment could not be processed.");
                return false;
            }

            // Update order status
            Status = OrderStatus.Processing;

            // Handle shipping for physical products
            if (ShippingMethod != null)
            {
                ShippingMethod.MarkAsShipped();
                Status = OrderStatus.Shipped;
            }

            // Send digital products immediately
            foreach (var item in _orderItems)
            {
                if (item.Product is DigitalProduct digitalProduct)
                {
                    Console.WriteLine($"\n📥 Digital Product: {digitalProduct.Name}");
                    Console.WriteLine(digitalProduct.GetDownloadInfo());
                }
            }

            // Add loyalty points for premium customers
            if (Customer is PremiumCustomer premiumCustomer)
            {
                int points = (int)(CalculateFinalTotal() / 10); // 1 point per $10
                premiumCustomer.AddLoyaltyPoints(points);
            }

            // Send notifications (POLYMORPHISM - multiple notification types)
            await SendNotificationsAsync(
                "Order Confirmed",
                $"Your order #{OrderId} has been confirmed! Total: ${CalculateFinalTotal():F2}");

            Console.WriteLine($"\n✅ Order #{OrderId} processed successfully!");
            return true;
        }

        // Send notifications through all channels
        private async Task SendNotificationsAsync(string subject, string message)
        {
            // POLYMORPHISM: Same method call, different behavior for each notification type
            foreach (var notificationSender in _notificationSenders)
            {
                await notificationSender.SendAsync(Customer.Email, subject, message);
            }
        }

        // Display order summary
        public void DisplayOrderSummary()
        {
            Console.WriteLine($"\n--- Order Summary ---");
            Console.WriteLine($"Order ID: {OrderId}");
            Console.WriteLine($"Customer: {Customer.FullName} ({Customer.Role})");
            Console.WriteLine($"Order Date: {OrderDate:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Shipping Address: {ShippingAddress}");

            Console.WriteLine($"\n--- Order Items ---");
            foreach (var item in _orderItems)
            {
                Console.WriteLine($"{item.Quantity}x {item.Product.Name} @ ${item.UnitPrice:F2} = ${item.GetSubtotal():F2}");
            }

            Console.WriteLine($"\n--- Price Breakdown ---");
            Console.WriteLine($"Subtotal:        ${CalculateSubtotal():F2}");
            Console.WriteLine($"Discounts:      -${CalculateDiscountAmount():F2}");
            Console.WriteLine($"Tax (8%):       +${CalculateTax():F2}");
            Console.WriteLine($"Shipping:       +${CalculateShippingCost():F2}");
            Console.WriteLine($"{'─',40}");
            Console.WriteLine($"TOTAL:           ${CalculateFinalTotal():F2}");

            if (PaymentMethod != null)
            {
                Console.WriteLine($"Payment Fee:    +${PaymentMethod.CalculateProcessingFee():F2}");
                Console.WriteLine($"FINAL TOTAL:     ${CalculateFinalTotal() + PaymentMethod.CalculateProcessingFee():F2}");
            }
        }
    }
}
