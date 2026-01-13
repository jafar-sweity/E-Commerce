using E_Commerce.Models.Products;

namespace E_Commerce.Models
{
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItem(Product product, int quantity)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero");
            UnitPrice = product.CalculateFinalPrice();
        }

        public decimal GetSubtotal()
        {
            return UnitPrice * Quantity;
        }
    }
}