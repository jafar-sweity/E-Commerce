namespace E_Commerce.Models.Discounts
{
    public class FixedAmountDiscount : Discount
    {
        public decimal DiscountAmount { get; private set; }
        public decimal MinimumOrderAmount { get; private set; }

        public FixedAmountDiscount(
            string code,
            string description,
            decimal discountAmount,
            DateTime validFrom,
            DateTime validTo,
            decimal minimumOrderAmount = 0)
            : base(code, description, validFrom, validTo)
        {
            DiscountAmount = discountAmount;
            MinimumOrderAmount = minimumOrderAmount;
        }

        public override decimal CalculateDiscount(decimal originalPrice, int quantity = 1)
        {
            if (!IsValid())
            {
                Console.WriteLine($"Discount code '{Code}' is not valid");
                return 0;
            }

            decimal totalPrice = originalPrice * quantity;

            if (totalPrice < MinimumOrderAmount)
            {
                Console.WriteLine($"  → Minimum order ${MinimumOrderAmount:F2} required for this discount");
                return 0;
            }

            return DiscountAmount;
        }

        public override string GetDiscountInfo()
        {
            return base.GetDiscountInfo() +
                   $"\nDiscount: ${DiscountAmount:F2} off" +
                   $"\nMinimum Order: ${MinimumOrderAmount:F2}";
        }
    }
}
