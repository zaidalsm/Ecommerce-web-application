namespace FinalProject.Models
{
    public class CheckoutModel
    {
        public string Name { get; set; } 
        public string Address { get; set; }
        public string Email { get; set; } 
        public string Phone { get; set; } 

        public decimal Subtotal { get; set; }
    }
}
