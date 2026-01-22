using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSlotController : ControllerBase
    {
        private readonly TimeSlotService timeSlotService;

        public TimeSlotController(TimeSlotService timeSlotService)
        {
            this.timeSlotService = timeSlotService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableTimeSlot()
        {
            try
            {
                var result = await timeSlotService.GetAvailableTimeSlotsAsync(); 
                if (!result.Any())
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No available time slots found",
                        Data = null
                    });
                }
                return Ok(new ApiResponse<List<TimeSlotDTO>>
                {
                    Success = true,
                    Message = "Available time slots retrieved successfully",
                    Data = result.Select(t => new TimeSlotDTO
                    {
                        EndTime = t.EndTime,
                        StartTime = t.StartTime,
                        Id = t.Id
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        
    }
}