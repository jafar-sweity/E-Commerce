namespace E_Commerce.Models.Discounts
{
    public class PercentageDiscount : Discount
    {
        public decimal PercentageOff { get; private set; }
        public decimal MaxDiscountAmount { get; private set; }

        public PercentageDiscount(
            string code,
            string description,
            decimal percentageOff,
            DateTime validFrom,
            DateTime validTo,
            decimal maxDiscountAmount = 100m)
            : base(code, description, validFrom, validTo)
        {
            if (percentageOff <= 0 || percentageOff > 100)
                throw new ArgumentException("Percentage must be between 0 and 100");

            PercentageOff = percentageOff;
            MaxDiscountAmount = maxDiscountAmount;
        }

        public override decimal CalculateDiscount(decimal originalPrice, int quantity = 1)
        {
            if (!IsValid())
            {
                Console.WriteLine($"Discount code '{Code}' is not valid");
                return 0;
            }

            decimal totalPrice = originalPrice * quantity;
            decimal discount = totalPrice * (PercentageOff / 100);

            // Apply max discount cap
            if (discount > MaxDiscountAmount)
            {
                discount = MaxDiscountAmount;
                Console.WriteLine($"  → Max discount cap applied: ${MaxDiscountAmount:F2}");
            }

            return discount;
        }

        public override string GetDiscountInfo()
        {
            return base.GetDiscountInfo() +
                   $"\nDiscount: {PercentageOff}% off" +
                   $"\nMax Discount: ${MaxDiscountAmount:F2}";
        }
    }
}
