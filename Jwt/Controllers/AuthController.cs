using Jwt.Context;
using Jwt.Entities;
using Jwt.Jwt;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(JwtDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserEntity user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var addUser = new UserEntity
            {
                Email = user.Email,
                Password = user.Password,
            };

            await _context.AddAsync(addUser);
            await _context.SaveChangesAsync();

            return Ok("Kayıt işlemi başarılı");

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(UserEntity request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.Password == request.Password);

            if (user is null)
            {
                return Unauthorized(new { message = "E-posta veya şifre hatalı" });
            }

            var jwtInfo = new JwtDto
            {
                Id = user.Id,
                Email = user.Email,
                Password = user.Password,
                SecretKey = _configuration["Jwt:SecretKey"]!,
                Issuer = _configuration["Jwt:Issuer"]!,
                Audience = _configuration["Jwt:Audience"]!,
                ExpireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]!)
            };

            var token = JwtHelper.GenerateJwtToken(jwtInfo);

            return Ok(token);

            

        }

    }
}
