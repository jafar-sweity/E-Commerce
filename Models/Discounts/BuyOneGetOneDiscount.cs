namespace E_Commerce.Models.Discounts
{
    public class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount(
            string code,
            string description,
            DateTime validFrom,
            DateTime validTo)
            : base(code, description, validFrom, validTo)
        {
        }

        public override decimal CalculateDiscount(decimal originalPrice, int quantity = 1)
        {
            if (!IsValid())
            {
                Console.WriteLine($"Discount code '{Code}' is not valid");
                return 0;
            }

            // For every 2 items, customer pays for 1
            int freeItems = quantity / 2;
            decimal discount = freeItems * originalPrice;

            Console.WriteLine($"  → Buy {quantity}, Get {freeItems} free!");

            return discount;
        }

        public override string GetDiscountInfo()
        {
            return base.GetDiscountInfo() +
                   $"\nOffer: Buy One Get One Free";
        }
    }
}
