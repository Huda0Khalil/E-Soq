namespace OrderService.Data.DTO
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }

    }
    public class loginResponse {
        public string token { get; set; }
    }
    
      
}

