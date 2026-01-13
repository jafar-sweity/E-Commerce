# 🛒 E-Commerce Order Management System

A comprehensive demonstration of **Object-Oriented Programming (OOP)** principles in C#, built as a complete e-commerce order management system.

## 📚 **Project Purpose**

This project is designed to demonstrate the **4 Pillars of OOP** in a real-world scenario:

1. **Encapsulation** - Data protection and validation
2. **Inheritance** - Code reuse through class hierarchies
3. **Polymorphism** - Same interface, different behaviors
4. **Abstraction** - Hiding complexity behind simple interfaces

## 🏗️ **Project Structure**

```
ECommerceSystem/
│
├── Models/
│   ├── Products/              # Product hierarchy
│   │   ├── Product.cs         # Abstract base class
│   │   ├── PhysicalProduct.cs # Physical goods with inventory
│   │   ├── DigitalProduct.cs  # Digital downloads
│   │   └── SubscriptionProduct.cs # Recurring services
│   │
│   ├── Users/                 # User hierarchy
│   │   ├── User.cs            # Abstract base class
│   │   ├── Customer.cs        # Regular customer
│   │   ├── PremiumCustomer.cs # Premium membership
│   │   └── Admin.cs           # System administrator
│   │
│   ├── Payments/              # Payment hierarchy
│   │   ├── Payment.cs         # Abstract base class
│   │   ├── CreditCardPayment.cs
│   │   ├── PayPalPayment.cs
│   │   └── BankTransferPayment.cs
│   │
│   ├── Shipping/              # Shipping hierarchy
│   │   ├── ShippingMethod.cs  # Abstract base class
│   │   ├── StandardShipping.cs
│   │   ├── ExpressShipping.cs
│   │   └── InternationalShipping.cs
│   │
│   ├── Notifications/         # Notification system (Interface-based)
│   │   ├── INotificationSender.cs # Interface
│   │   ├── EmailNotification.cs
│   │   ├── SmsNotification.cs
│   │   └── PushNotification.cs
│   │
│   ├── Discounts/             # Discount hierarchy
│   │   ├── Discount.cs        # Abstract base class
│   │   ├── PercentageDiscount.cs
│   │   ├── FixedAmountDiscount.cs
│   │   └── BuyOneGetOneDiscount.cs
│   │
│   ├── Order.cs               # Main orchestrator class
│   └── OrderItem.cs           # Order line item
│
├── Enums/
│   ├── OrderStatus.cs
│   ├── PaymentStatus.cs
│   ├── UserRole.cs
│   └── BillingCycle.cs
│
└── Program.cs                 # Demo application
```

## 🎯 **How Each OOP Pillar is Demonstrated**

### 1️⃣ **Encapsulation**

**What it is:** Bundling data with methods that operate on that data, and restricting direct access.

**Where it's used:**

- **User class:** Password is hashed and stored privately - never exposed as plain text
- **PhysicalProduct:** Stock quantity validated to never go negative
- **CreditCardPayment:** Only last 4 digits of card stored, full number never saved
- **Payment:** Amount validated to be positive
- **Product:** Price validated to never be negative

**Example:**

```csharp
// BAD - No encapsulation
public class User {
    public string Password; // Anyone can read/modify!
}

// GOOD - With encapsulation
public class User {
    private string _passwordHash; // Hidden

    public void SetPassword(string password) {
        // Validation + Hashing
        _passwordHash = HashPassword(password);
    }

    public bool ValidatePassword(string password) {
        return HashPassword(password) == _passwordHash;
    }
}
```

---

### 2️⃣ **Inheritance**

**What it is:** Creating new classes based on existing classes to reuse code.

**Where it's used:**

- **Product Hierarchy:** `Product` → `PhysicalProduct`, `DigitalProduct`, `SubscriptionProduct`
- **User Hierarchy:** `User` → `Customer` → `PremiumCustomer`, `Admin`
- **Payment Hierarchy:** `Payment` → `CreditCardPayment`, `PayPalPayment`, `BankTransferPayment`
- **Shipping Hierarchy:** `ShippingMethod` → `StandardShipping`, `ExpressShipping`, `InternationalShipping`

**Example:**

```csharp
// Base class - common features
public abstract class Product {
    public string Name { get; set; }
    public decimal Price { get; set; }

    public abstract decimal CalculateFinalPrice();
}

// Derived class - specialized features
public class PhysicalProduct : Product {
    public decimal Weight { get; set; }

    public override decimal CalculateFinalPrice() {
        // Physical products add heavy item fee
        return Weight > 10 ? Price + 5 : Price;
    }
}
```

---

### 3️⃣ **Polymorphism**

**What it is:** Same method call, different behavior based on object type.

**Where it's used:**

- **Product.CalculateFinalPrice():** Different calculation for Physical/Digital/Subscription
- **Payment.ProcessAsync():** Different processing for CreditCard/PayPal/BankTransfer
- **ShippingMethod.CalculateShippingCost():** Different rates for Standard/Express/International
- **User.DiscountRate:** Different discount for Customer/PremiumCustomer/Admin
- **INotificationSender.SendAsync():** Different sending for Email/SMS/Push

**Example:**

```csharp
// Polymorphism in action
Product[] products = {
    new PhysicalProduct(...),
    new DigitalProduct(...),
    new SubscriptionProduct(...)
};

foreach (var product in products) {
    // Same method call, different behavior!
    decimal price = product.CalculateFinalPrice();
    Console.WriteLine($"{product.Name}: ${price}");
}
```

---

### 4️⃣ **Abstraction**

**What it is:** Hiding complex implementation details behind simple interfaces.

**Where it's used:**

- **Abstract classes:** `Product`, `Payment`, `ShippingMethod`, `User`, `Discount`
- **Interfaces:** `INotificationSender`
- **Order class:** Complex price calculation hidden behind simple `CalculateFinalTotal()`
- **Payment processing:** Complex payment gateway logic hidden behind `ProcessAsync()`

**Example:**

```csharp
// User doesn't need to know HOW payment is processed
var payment = new CreditCardPayment(...);
bool success = await payment.ProcessAsync(); // Simple call, complex logic hidden

// Order calculation hides all complexity
var total = order.CalculateFinalTotal(); // Handles discounts, tax, shipping internally
```

---

## 🚀 **How to Run**

1. **Clone the repository:**

2. **Open in Visual Studio or VS Code:**

   ```bash
   dotnet run
   ```

3. **Watch the demo scenarios:**
   - Scenario 1: Regular customer order with mixed products
   - Scenario 2: Premium customer with benefits
   - Scenario 3: Polymorphism demonstration

## 📖 **Key Learning Points**

### **Product Hierarchy:**

- **PhysicalProduct:** Has weight, dimensions, stock - requires shipping
- **DigitalProduct:** Has download link, license key - instant delivery
- **SubscriptionProduct:** Has billing cycle, auto-renewal - recurring payments

### **User Hierarchy:**

- **Customer:** 0% discount, standard shipping rates
- **PremiumCustomer:** 10-20% discount, FREE shipping, loyalty points
- **Admin:** No discounts (don't buy), manage system

### **Payment Methods:**

- **CreditCard:** 2.9% + $0.30 fee, instant processing
- **PayPal:** 3.49% + $0.49 fee, requires authorization
- **BankTransfer:** Fixed $5 fee, 3-day processing, manual verification

### **Shipping Methods:**

- **Standard:** $5 + $0.50/kg, 5-7 days, USA only
- **Express:** $15 + $1/kg + $5 priority, 1-2 days, USA only
- **International:** $25 + $2/kg + customs, 10-15 days, selected countries

## 🎓 **Educational Value**

This project demonstrates:

- ✅ Real-world application of OOP principles
- ✅ Proper use of abstract classes vs interfaces
- ✅ Polymorphic method calls and behavior
- ✅ Data encapsulation and validation
- ✅ Complex business logic organization
- ✅ Clean, maintainable code structure

## 🔧 **Future Enhancements**

This project is intentionally built WITHOUT SOLID principles to serve as a baseline.

**Next steps:**

1. Refactor to apply SOLID principles
2. Add dependency injection
3. Implement repository pattern
4. Add unit tests
5. Connect to actual database

## 📝 **Notes**

- This is a **console application** for educational purposes
- **No actual payment processing** - all simulated
- **No database** - data exists in memory only
- Focus is on **OOP principles**, not production features

## 👨‍💻 **Author**

**Jafar Sweiti**

- GitHub: [@jafar-sweity](https://github.com/jafar-sweity)
- Email: jata1518@gmail.com
- LinkedIn: [jafar-sweiti](https://linkedin.com/in/jafar-sweiti)

## 📄 **License**

This project is open source and available for educational purposes.

---

**⭐ If this helped you understand OOP, please star the repository!**
