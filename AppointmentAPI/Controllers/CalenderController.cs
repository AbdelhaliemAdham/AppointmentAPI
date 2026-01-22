using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalenderController : ControllerBase
    {
        private readonly CalenderDayService calenderDayService;

        public CalenderController(CalenderDayService calenderDayService)
        {
            this.calenderDayService = calenderDayService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAvailableCalender()
        {
            var calenders = await calenderDayService.GetAvailableCalenderDayAsync();
            return Ok(new ApiResponse<List<CalenderDayDTO>>
            {
                Data = calenders,
                Success = true,
                Message = "Available calender days retrieved successfully"
            });
        }

    }
}
