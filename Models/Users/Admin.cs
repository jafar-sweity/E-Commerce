using E_Commerce.Enums;

namespace E_Commerce.Models.Users
{
    // INHERITANCE: Admin IS-A User
    // WHY: Admins have completely different capabilities than customers
    public class Admin : User
    {
        // Admin-specific properties
        public string Department { get; private set; }
        public List<string> Permissions { get; private set; }
        public DateTime? LastAdminActionAt { get; private set; }

        // Constructor
        public Admin(
            int id,
            string firstName,
            string lastName,
            string email,
            string password,
            string department,
            List<string> permissions = null)
            : base(id, firstName, lastName, email, password)
        {
            Department = department;
            Permissions = permissions ?? new List<string>
            {
                "VIEW_ORDERS",
                "MANAGE_PRODUCTS",
                "MANAGE_USERS",
                "VIEW_REPORTS"
            };
        }

        // OVERRIDE: Admins don't get discounts (they don't buy)
        public override decimal DiscountRate => 0.00m;

        // OVERRIDE: Admin role
        public override UserRole Role => UserRole.Admin;

        // OVERRIDE: Display admin privileges
        public override void DisplayPrivileges()
        {
            Console.WriteLine($"\n=== Admin Privileges for {FullName} ===");
            Console.WriteLine($"✓ Department: {Department}");
            Console.WriteLine("✓ Full access to manage products, users, and orders");
            Console.WriteLine("✓ Access to detailed reports and analytics");
            Console.WriteLine("✓ System configuration capabilities");
            Console.WriteLine($"✓ Permissions: {string.Join(", ", Permissions)}");
        }

        // OVERRIDE: Add admin-specific info
        public override string GetUserInfo()
        {
            string baseInfo = base.GetUserInfo();
            return baseInfo +
                   $"\nDepartment: {Department}\n" +
                   $"Permissions: {string.Join(", ", Permissions)}\n" +
                   $"Last Admin Action: {(LastAdminActionAt.HasValue ? LastAdminActionAt.Value.ToString() : "No actions recorded")}";
        }

        // Admin-specific methods
        public bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }

        public void AddPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(permission))
                throw new ArgumentException("Permission cannot be empty");

            if (Permissions.Contains(permission))
            {
                Console.WriteLine($"Permission '{permission}' already exists");
                return;
            }

            Permissions.Add(permission);
            Console.WriteLine($"Permission '{permission}' added to {FullName}");
            RecordAdminAction();
        }

        public void RemovePermission(string permission)
        {
            if (Permissions.Remove(permission))
            {
                Console.WriteLine($"Permission '{permission}' removed from {FullName}");
                RecordAdminAction();
            }
            else
            {
                Console.WriteLine($"Permission '{permission}' not found");
            }
        }

        public void ViewAllOrders()
        {
            if (!HasPermission("VIEW_ORDERS"))
            {
                Console.WriteLine("Access denied: Missing VIEW_ORDERS permission");
                return;
            }

            Console.WriteLine($"{FullName} is viewing all orders...");
            RecordAdminAction();
        }

        public void ManageProducts()
        {
            if (!HasPermission("MANAGE_PRODUCTS"))
            {
                Console.WriteLine("Access denied: Missing MANAGE_PRODUCTS permission");
                return;
            }

            Console.WriteLine($"{FullName} is managing products...");
            RecordAdminAction();
        }

        public void GenerateReport(string reportType)
        {
            if (!HasPermission("VIEW_REPORTS"))
            {
                Console.WriteLine("Access denied: Missing VIEW_REPORTS permission");
                return;
            }

            Console.WriteLine($"{FullName} is generating {reportType} report...");
            RecordAdminAction();
        }

        private void RecordAdminAction()
        {
            LastAdminActionAt = DateTime.Now;
        }
    }
}