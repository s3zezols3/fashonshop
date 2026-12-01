namespace FashionEyewearStore.Models
{
    public class CartItem
    {
        public EyewearProduct Product { get; set; } = new();
        public int Quantity { get; set; }
        public decimal Subtotal => Product.Price * Quantity;
    }
}
