namespace EcommerceApp.Models
{

    public class ProductCart
    {
        public required List<CartItem> CartItems { get; set; }
        public required List<Product> Products { get; set; }

    }

}
