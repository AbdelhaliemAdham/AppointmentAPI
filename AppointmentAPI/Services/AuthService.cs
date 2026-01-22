using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Repository;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace AppointmentAPI.Services
{
    public class AuthService
    {
        private readonly UserRepository userRepository;
        private readonly IConfiguration configuration;

        public AuthService(UserRepository userRepository,IConfiguration configuration)
        {
            this.userRepository = userRepository;
            this.configuration = configuration;
        }
        public async Task<User?> Register(RegisterDTO registerDTO)
        {
            if(registerDTO.Email == null || registerDTO.Password == null || registerDTO.Name == null)
            {
                throw new Exception("Invalid Data");
            }
            var user =  await userRepository.GetUserByEmailAsync(registerDTO.Email!)!;
            if(user != null)
            {
                throw new Exception("Email Already Exists");
            }
            return await userRepository.CreateUserAsync(new User
            {
                Email = registerDTO.Email,
                Name = registerDTO.Name,
                Password = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password),
                Role = "User"
            });
        }
        public async Task<string?> Login(LoginDTO loginDTO)
        {
            if(loginDTO.Email == null || loginDTO.Password == null)
            {
                throw new Exception("Invalid Data");
            }
            var user = await userRepository.GetUserByEmailAsync(loginDTO.Email!)!;
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.Password))
            {
                return null;
            }
            return GenerateToken(user);
        }

        private string? GenerateToken(User user)
        {
            var jwtSetting = configuration.GetSection("JWTSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]{
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email!),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role!)
            };

            var token = new JwtSecurityToken(
                signingCredentials: creds,
                claims:claims,
                expires:DateTime.Now.AddMinutes(double.Parse(jwtSetting["ExpiryInMinutes"]!)),
                issuer: jwtSetting["Issuer"],
                audience: jwtSetting["Audience"]
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
           
            
        }
    }
}
