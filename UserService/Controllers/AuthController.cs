using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Data.DTOs;
using UserService.Data.Entities;
using UserService.Services.Email;


namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly IEmailService _emailService;

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IDistributedCache _cache;
        private readonly RoleManager<string> _userRole;
        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, IConfiguration configuration, IDistributedCache cache, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _cache = cache;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAdmin([FromForm]RegisterDto model)
        {
            var user = new User { UserName = model.UserName, Email = model.Email, Address = model.Address, PhoneNumber = model.PhoneNumber, FullName = model.FullName };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);
            try
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("User registered!");
        }
        // we use role inside loginDto 
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromFormAttribute] LoginDto model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                var role = await _userManager.GetRolesAsync(user);
                // Generate JWT token
                var token = GenerateJwtToken(user, role[0]);
                //store token in redis cache 
                var cacheKey = $"jwt:{token}";
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(36000) // token lifetime
                };
                await _cache.SetAsync("Token", Encoding.UTF8.GetBytes(token), options);

                //if (string.IsNullOrEmpty(cachedValue))
                //{
                //    //var cacheKey = $"jwt:{token}";
                //    var options = new DistributedCacheEntryOptions
                //    {
                //        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15) // token lifetime
                //    };

                //    await _cache.SetStringAsync(cacheKey, "Token", options);
                //}
               

                //return Ok(new { token });
                //Send code by email
                //var code = new Random().Next(100000, 999999).ToString();

                //// Store code temporarily in memory
                //_cache.Set($"2fa:{user.UserName}", code, TimeSpan.FromMinutes(5));

                //await _emailService.SendEmailAsync(user.Email, "Your Login Code", $"Code: {code}");
                return Ok(new { Token = token, Role = role  });
            }

            return Unauthorized("Invalid credentials");
            //var user = await _userManager.FindByNameAsync(model.Username);
            //if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            //{
            //    var token = GenerateJwtToken(user);
            //    return Ok(new { token });
            //}

            //return Unauthorized();
        }
        //Verify the code
        //does't test 
        //[HttpPost("verify")]
        /*
        public IActionResult VerifyCode(string username, string code)
        {
            if (_cache.TryGetValue($"2fa:{username}", out string correctCode) && correctCode == code)
            {
                _cache.Remove($"2fa:{username}");
                return Ok("Verified!");
            }

            return Unauthorized("Invalid or expired code");
        }

        */
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        { 
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            await _cache.RemoveAsync($"Token");

            return Ok("Logged out successfully");
        }
        [HttpGet("{id}")]

        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return NotFound("User not found");
            }
            return Ok(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.PhoneNumber,
                user.FullName,
                user.Address
            });
        }
        private string GenerateJwtToken(IdentityUser user, string role)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("userId", user.Id),
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Role,role)
    };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    } 
}