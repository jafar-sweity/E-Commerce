using E_Commerce.Enums;

namespace E_Commerce.Models.Users
{
    // INHERITANCE: PremiumCustomer IS-A Customer (multi-level inheritance)
    // WHY: Premium customers have all customer features PLUS premium benefits
    public class PremiumCustomer : Customer
    {
        // Premium-specific properties
        public DateTime MembershipStartDate { get; private set; }
        public int MembershipLevel { get; private set; } // 1 = Silver, 2 = Gold, 3 = Platinum
        public int LoyaltyPoints { get; private set; }

        // Constructor - calls base constructor     
        // Constructor
        public PremiumCustomer(
            int id,
            string firstName,
            string lastName,
            string email,
            string password,
            string shippingAddress = null,
            string phoneNumber = null,
            int membershipLevel = 1)
            : base(id, firstName, lastName, email, password, shippingAddress, phoneNumber)
        {
            MembershipStartDate = DateTime.Now;
            MembershipLevel = membershipLevel;
            LoyaltyPoints = 0;
        }

        // OVERRIDE: Premium customers get discount based on membership level
        // POLYMORPHISM: Different from regular Customer
        public override decimal DiscountRate
        {
            get
            {
                return MembershipLevel switch
                {
                    1 => 0.10m,  // Silver: 10% discount
                    2 => 0.15m,  // Gold: 15% discount
                    3 => 0.20m,  // Platinum: 20% discount
                    _ => 0.10m
                };
            }
        }

        // OVERRIDE: Premium customer role
        public override UserRole Role => UserRole.PremiumCustomer;

        // OVERRIDE: Display premium privileges
        public override void DisplayPrivileges()
        {
            Console.WriteLine($"\n=== Premium Customer Privileges for {FullName} ===");
            Console.WriteLine($"✓ Membership Level: {GetMembershipLevelName()}");
            Console.WriteLine($"✓ Discount Rate: {DiscountRate * 100}%");
            Console.WriteLine("✓ FREE shipping on all orders");
            Console.WriteLine("✓ Priority customer support");
            Console.WriteLine("✓ Early access to new products");
            Console.WriteLine("✓ Exclusive deals and promotions");
            Console.WriteLine($"✓ Loyalty Points: {LoyaltyPoints}");
            Console.WriteLine("✓ Extended return period (60 days)");
        }

        // OVERRIDE: Add premium-specific info
        public override string GetUserInfo()
        {
            string baseInfo = base.GetUserInfo();

            return baseInfo +
                   $"\nMembership Level: {GetMembershipLevelName()}\n" +
                   $"Member Since: {MembershipStartDate:yyyy-MM-dd}\n" +
                   $"Loyalty Points: {LoyaltyPoints}\n" +
                   $"Premium Discount: {DiscountRate * 100}%";
        }

        // Premium-specific methods
        public string GetMembershipLevelName()
        {
            return MembershipLevel switch
            {
                1 => "Silver",
                2 => "Gold",
                3 => "Platinum",
                _ => "Unknown"
            };
        }

        public void AddLoyaltyPoints(int points)
        {
            if (points <= 0)
                throw new ArgumentException("Points must be positive");

            LoyaltyPoints += points;
            Console.WriteLine($"{points} loyalty points added. Total: {LoyaltyPoints}");
        }

        public bool RedeemLoyaltyPoints(int points)
        {
            if (points <= 0)
                throw new ArgumentException("Points must be positive");

            if (points > LoyaltyPoints)
            {
                Console.WriteLine($"Insufficient points. Available: {LoyaltyPoints}");
                return false;
            }

            LoyaltyPoints -= points;
            Console.WriteLine($"{points} loyalty points redeemed. Remaining: {LoyaltyPoints}");
            return true;
        }

        public void UpgradeMembership()
        {
            if (MembershipLevel >= 3)
            {
                Console.WriteLine("Already at highest membership level (Platinum)");
                return;
            }

            MembershipLevel++;
            Console.WriteLine($"Membership upgraded to {GetMembershipLevelName()}!");
            Console.WriteLine($"New discount rate: {DiscountRate * 100}%");
        }

        public bool IsFreeShippingEligible()
        {
            return true; // Premium customers always get free shipping
        }
    }
}