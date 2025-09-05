namespace OrderService.Data.DTO
{
    public class ShippingDto
    {
        public string UserName { get; set; }
        public string RecipientName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string? PaymentMethod { get; set; } = "cache";
    }
}
