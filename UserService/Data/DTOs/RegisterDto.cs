using System.ComponentModel.DataAnnotations;
using UserService.Data.Entities;

namespace UserService.Data.DTOs
{
    public class RegisterDto
    {
        [MinLength(5)]
        [MaxLength(10)]
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }

        public string Role { get; set; }
        public string Password { get; set; }

    }
}
