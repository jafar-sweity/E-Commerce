using E_Commerce.Enums;
using System.Security.Cryptography;
using System.Text;

namespace E_Commerce.Models.Users
{
    // ABSTRACT CLASS: Base for all user types
    // WHY: All users share authentication logic but have different privileges
    public abstract class User
    {
        // ENCAPSULATION: Private fields for sensitive data
        private string _passwordHash;
        private string _passwordSalt;
        private string _email;

        // Properties
        public int Id { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastLoginAt { get; private set; }
        public bool IsActive { get; private set; }

        // Property with validation
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty");

                if (!value.Contains("@"))
                    throw new ArgumentException("Invalid email format");

                _email = value;
            }
        }

        // Computed property - full name
        public string FullName => $"{FirstName} {LastName}";

        // ABSTRACT PROPERTY: Each user type has different discount rate
        public abstract decimal DiscountRate { get; }

        // ABSTRACT PROPERTY: Each user type has different role
        public abstract UserRole Role { get; }

        // Protected constructor - only derived classes can call
        protected User(int id, string firstName, string lastName, string email, string password)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email; // Uses property setter with validation
            CreatedAt = DateTime.Now;
            IsActive = true;

            // Hash password on creation
            SetPassword(password);
        }

        // ENCAPSULATION: Password setting with hashing
        // WHY: Never store plain text passwords!
        public void SetPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            if (password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters");

            // Generate salt
            _passwordSalt = GenerateSalt();

            // Hash password with salt
            _passwordHash = HashPassword(password, _passwordSalt);
        }

        // ENCAPSULATION: Password verification without exposing hash
        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            string hash = HashPassword(password, _passwordSalt);
            return hash == _passwordHash;
        }

        // Private helper methods - implementation details hidden
        private string GenerateSalt()
        {
            byte[] saltBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                string saltedPassword = password + salt;
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                return Convert.ToBase64String(bytes);
            }
        }

        // Common methods for all users
        public void Login()
        {
            LastLoginAt = DateTime.Now;
            Console.WriteLine($"{FullName} logged in at {LastLoginAt}");
        }

        public void Deactivate()
        {
            IsActive = false;
            Console.WriteLine($"User {FullName} has been deactivated");
        }

        public void Activate()
        {
            IsActive = true;
            Console.WriteLine($"User {FullName} has been activated");
        }

        // VIRTUAL METHOD: Can be overridden by derived classes 
        public virtual string GetUserInfo()
        {
            return $"User ID: {Id}\n" +
                   $"Name: {FullName}\n" +
                   $"Email: {Email}\n" +
                   $"Role: {Role}\n" +
                   $"Status: {(IsActive ? "Active" : "Inactive")}\n" +
                   $"Member Since: {CreatedAt:yyyy-MM-dd}";
        }

        // ABSTRACT METHOD: Each user type can perform different actions
        public abstract void DisplayPrivileges();
    }
}
