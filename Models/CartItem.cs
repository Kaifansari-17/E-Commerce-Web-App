namespace EcommerceApp.Models
{
    public class CartItem
    {
        public int CartID { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public string Productname { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

    }

}
