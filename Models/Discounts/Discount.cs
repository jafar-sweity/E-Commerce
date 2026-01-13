namespace E_Commerce.Models.Discounts
{
    public abstract class Discount
    {
        public string Code { get; private set; }
        public string Description { get; set; }
        public DateTime ValidFrom { get; private set; }
        public DateTime ValidTo { get; private set; }
        public bool IsActive { get; set; }

        protected Discount(string code, string description, DateTime validFrom, DateTime validTo)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
            Description = description;
            ValidFrom = validFrom;
            ValidTo = validTo;
            IsActive = true;
        }

        // ABSTRACT: Each discount calculates differently
        public abstract decimal CalculateDiscount(decimal originalPrice, int quantity = 1);

        public bool IsValid()
        {
            DateTime now = DateTime.Now;
            return IsActive && now >= ValidFrom && now <= ValidTo;
        }

        public virtual string GetDiscountInfo()
        {
            return $"Code: {Code}\n" +
                   $"Description: {Description}\n" +
                   $"Valid: {ValidFrom:yyyy-MM-dd} to {ValidTo:yyyy-MM-dd}\n" +
                   $"Status: {(IsValid() ? "Active" : "Inactive")}";
        }

    }
}
