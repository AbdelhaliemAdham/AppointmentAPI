using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Repository;
using AppointmentAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService authService, UserRepository userRepository) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {

            try
            {
                if (registerDTO.Email is null || registerDTO.Name is null || registerDTO.Password is null)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Message = "Email, Name and Password are required.",
                        Success = false,
                        Data = null
                    });
                }
                if (await userRepository.GetUserByEmailAsync(registerDTO.Email)! != null)
                {
                    return Conflict(new ApiResponse<string>
                    {
                        Message = "Email is already in use.",
                        Success = false,
                        Data = null
                    });
                }
                var result = await authService.Register(registerDTO);
                if (result == null)
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Message = "Registration failed.",
                        Success = false,
                        Data = null
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            try
            {
                if (loginDTO.Email is null || loginDTO.Password is null)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Message = "Email and Password are required.",
                        Success = false,
                        Data = null
                    });
                }
                var token = await authService.Login(loginDTO);
                if (token == null)
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Message = "Invalid email or password.",
                        Success = false,
                        Data = null
                    });
                }
               
                return Ok(new ApiResponse<object>
                {
                    Message = "Login successful.",
                    Success = true,
                    Data = new
                    {
                        token
                    }
                    
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
} 
