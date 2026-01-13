namespace E_Commerce.Models.Products
{
    // INHERITANCE: DigitalProduct IS-A Product
    // WHY: Different from physical - no shipping, instant delivery
    public class DigitalProduct : Product
    {

        public string DownloadUrl { get; private set; }
        public decimal FileSizeInMB { get; private set; }
        public string FileFormat { get; private set; }

        // ENCAPSULATION: License key is private, only accessible through method
        private string _licenseKey;

        public DigitalProduct(
        int id,
        string name,
        decimal price,
        string downloadUrl,
        decimal fileSizeInMB,
        string fileFormat)
        : base(id, name, price, "Digital")
        {
            DownloadUrl = downloadUrl;
            FileSizeInMB = fileSizeInMB;
            FileFormat = fileFormat;
            // License key generated on creation
            _licenseKey = GenerateLicenseKey();
        }

        // OVERRIDE: Digital products have no additional fees
        // POLYMORPHISM: Different from physical products
        public override decimal CalculateFinalPrice()
        {
            decimal finalPrice = Price;

            // Business rule: Large files have storage fee
            if (FileSizeInMB > 1000) // Over 1GB
            {
                decimal storageFee = 2.00m;
                finalPrice += storageFee;
                Console.WriteLine($"  → Large file storage fee: ${storageFee:F2}");
            }

            return finalPrice;
        }

        // OVERRIDE: Digital products don't need shipping
        public override bool RequiresShipping()
        {
            return false;
        }


        // OVERRIDE: Add digital-specific details
        public override string GetProductDetails()
        {
            string baseDetails = base.GetProductDetails();

            return baseDetails +
                   $"\nFile Size: {FileSizeInMB}MB" +
                   $"\nFormat: {FileFormat}" +
                   $"\nDelivery: Instant Download";
        }

        // OVERRIDE: Digital products are always available
        public override bool IsAvailable()
        {
            return true; // No inventory limits for digital products
        }

        // Digital product specific methods
        private string GenerateLicenseKey()
        {
            // Simple license key generation
            // In real system, this would be more complex
            return $"{Id}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }

        public string GetLicenseKey()
        {
            // ENCAPSULATION: Controlled access to license key
            // Could add validation here (e.g., check if user purchased)
            return _licenseKey;
        }

        public void RegenerateLicenseKey()
        {
            _licenseKey = GenerateLicenseKey();
            Console.WriteLine($"New license key generated for {Name}");
        }

        public string GetDownloadInfo()
        {
            return $"Download Link: {DownloadUrl}\n" +
                   $"File Size: {FileSizeInMB}MB\n" +
                   $"Format: {FileFormat}\n" +
                   $"License Key: {_licenseKey}";
        }
    }
}
