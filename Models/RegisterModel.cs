namespace EcommerceApp.Models
{
    public class RegisterModel
    {
        public int? UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Phone { get; set; }       // ✅ Change to string
        public string Email { get; set; }
        public string Gender { get; set; }
        public int Pincode { get; set; }     // ✅ Change to string
        public string Role { get; set; }
    }
}
