using AppointmentAPI.Data;
using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Repository;
using AppointmentAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController(TimeSlotRepository timeSlotRepository, AppDbContext appDbContext,EmailService emailService) : ControllerBase
    {
        [HttpPost("book")]
        [Authorize]
        public async Task<IActionResult> Book(string timeSlotId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if(userIdClaim == null)
                return Unauthorized(new ApiResponse<string>
                {
                     Message = "User ID claim not found",
                     Success = false,
                     Data = null
                });
            var timeslotGuid = Guid.Parse(timeSlotId);

            var slot = await timeSlotRepository.GetByIdAsync(timeslotGuid);

            if (slot == null || !slot.IsAvailable)
                return BadRequest(new ApiResponse<string>
                {
                    Message = "Time slot is Already booked",
                    Success = false,
                    Data = null
                });
            var userId = Guid.Parse(userIdClaim.Value);

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TimeSlotId = slot.Id,
                 Status = AppointmentStatus.Pending,
            };

             slot.IsAvailable = false;
             appDbContext.TimeSlots.Update(slot);

            appDbContext.Appointments.Add(appointment);
            await appDbContext.SaveChangesAsync();

            return Ok(new ApiResponse<string>
            {
                Data = null,
                Success = true,
                Message = "Appointment booked successfully"
            });
        }

        [HttpGet("userAppointments")]
        [Authorize]
        public async Task<IActionResult> GetUserAppointments()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var appointments = await appDbContext.Appointments
                .Include(a => a.TimeSlot)
                .Where(a => a.UserId == userId && a.TimeSlot.StartTime > DateTime.UtcNow)
                .OrderBy(t => t.TimeSlot.StartTime)
                .ToListAsync();
            return Ok(new ApiResponse<List<AppointmentResponseDTO>>
            {
                Data = appointments.Select(a => new AppointmentResponseDTO
                {
                    Id = a.Id,
                    Status = a.Status.ToString(),
                    Date = a.TimeSlot.StartTime.Date.ToString(@"yyyy-MM-dd"),
                    StartTime = a.TimeSlot.StartTime.ToString(@"hh\:mm"),
                    EndTime = a.TimeSlot.EndTime.ToString(@"hh\:mm")
                }).ToList(),
                Success = true,
                Message = "User appointments retrieved successfully"

            });


        }

        [HttpPatch("approve/{appointmentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveAppointment(Guid appointmentId)
        {
            var appointment = await appDbContext.Appointments.FindAsync(appointmentId);
            if (appointment == null)
                return NotFound(new ApiResponse<string>
                {
                    Message = "Appointment not found",
                    Success = false,
                    Data = null,
                });
            appointment.Status = AppointmentStatus.Approved;
            await appDbContext.SaveChangesAsync();
            User user =  appDbContext.Users.Find(appointment.UserId)!;
            TimeSlot timeSlot = appDbContext.TimeSlots.Find(appointment.TimeSlotId)!;
            var date = timeSlot.StartTime.ToString("yyyy-MM-dd");
            var time = timeSlot.StartTime.ToString("HH:mm");

            await emailService.SendEmailAsync(
                user.Email!,
                "Your Appointment Has Been Approved",
                $@"
    <h2>Appointment Approved</h2>
    <p>Your appointment on <strong>{date}</strong> at <strong>{time}</strong> has been approved.</p>
    <p>We look forward to seeing you.</p>
    "
            );
            return Ok(new ApiResponse<string>
            {
                Data = null,
                Success = true,
                Message = "Appointment approved successfully"
            });
        }

        [HttpPatch("cancel/{appointmentId}")]
        [Authorize]
        public async Task<IActionResult> CancelAppointment(Guid appointmentId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var appointment = await appDbContext.Appointments
                .Include(a => a.TimeSlot)
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.UserId == userId);
            if (appointment == null)
                return NotFound("Appointment not found");
            appointment.Status = AppointmentStatus.Cancelled;
            appointment.TimeSlot.IsAvailable = true;
            await appDbContext.SaveChangesAsync();
            return Ok(new ApiResponse<string>
            {
                Data = null,
                Success = true,
                Message = "Appointment cancelled successfully"
            });
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAppointments()
        {
                       var appointments = await appDbContext.Appointments
                .Include(a => a.TimeSlot)
                .Include(a => a.User).
                 Where(t => t.TimeSlot.StartTime > DateTime.UtcNow).
                 OrderBy(t => t.TimeSlot.StartTime)
                .ToListAsync();
            return Ok(new ApiResponse<List<AdminAppointmentDTO>>
            {
                Data = appointments.Select(a => new AdminAppointmentDTO
                {
                    Id = a.Id,
                    UserEmail = a.User.Email!,
                    Status = a.Status.ToString(),
                    Date = a.TimeSlot.StartTime.Date.ToString(@"yyyy-MM-dd"),
                    StartTime = a.TimeSlot.StartTime.ToString(@"hh\:mm"),
                    EndTime = a.TimeSlot.EndTime.ToString(@"hh\:mm")
                }).ToList(),
                Success = true,
                Message = "All appointments retrieved successfully"
            });
        }
        [HttpPatch("reschedule")]
        [Authorize]
        public async Task<IActionResult> RescheduleAppointment(string appointmentId, string newTimeSlotId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            
            Guid.TryParse(appointmentId, out Guid appointmentGuid);
            Guid.TryParse(newTimeSlotId, out Guid newTimeSlotGuid);

            var appointment = await appDbContext.Appointments.
                Include(a => a.TimeSlot)
                .Include(a => a.User).
                Where(a => a.Id == appointmentGuid && a.UserId == userId)
                .FirstOrDefaultAsync();
            if(appointment == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Appointment not Found",
                    Data = null
                });
            }
            var timeSlot = await timeSlotRepository.GetByIdAsync(newTimeSlotGuid);
            if (timeSlot == null || !timeSlot.IsAvailable)
            {
                return BadRequest(
                    new ApiResponse<string>
                    {
                        Success = false,
                        Message = "time slot is not available",
                        Data = null
                    });
            }
            //free  old time slot
            appointment.TimeSlot.IsAvailable = true;
            //assign new timeslot
            appointment.TimeSlotId = timeSlot.Id;
            appointment.TimeSlot = timeSlot;
            timeSlot.IsAvailable = false;
            appointment.Status = AppointmentStatus.Pending;
            await appDbContext.SaveChangesAsync();

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Appointment rescheduled successfully",
                Data = null
            });


        }
    }

}
