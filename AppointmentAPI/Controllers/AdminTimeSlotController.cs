using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminTimeSlotController : ControllerBase
    {
        private readonly TimeSlotService timeSlotService;

        public AdminTimeSlotController(TimeSlotService timeSlotService)
        {
            this.timeSlotService = timeSlotService;
        }
        [HttpPost("Create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTimeSlot(CreateTimeSlotDTO createTimeSlotDTO)
        {
            try
            {
                var result = await timeSlotService.CreateTimeSlotAsync(createTimeSlotDTO);
                if (!result)
                {
                    return BadRequest("Failed to create the time slot. It may already exist.");
                }
                return Ok(new ApiResponse<object>
                {
                    Success =true,
                    Message = "Time slot created successfully",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPatch("{id}/disable")]
        public async Task<IActionResult> Disable([FromRoute] Guid id)
        {
            var result = await timeSlotService.CancelTimeSlotAsync(id);
            if (!result)
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"There is No Time Slot with this id {id}",
                    Data = null
                });

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Time slot disabled successfully",
                Data = null
            });
        }
    }
}
