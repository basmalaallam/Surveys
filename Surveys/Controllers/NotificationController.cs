using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public NotificationController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetNotifications")]
        public async Task<ActionResult> GetNotifications()
        {
            var notifications = await _context.Notifications.ToListAsync();
            return Ok(notifications);
        }

        [HttpGet("GetNotificationsByEmployee/{employeeId}")]
        public async Task<ActionResult> GetNotificationsByEmployee(int employeeId)
        {
            // What the bell icon / notification list in the UI would actually call
            var notifications = await _context.Notifications
                .Where(n => n.EmployeeId == employeeId)
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();

            return Ok(notifications);
        }

        [HttpPost("AddNotification")]
        public async Task<ActionResult> AddNotification(NotificationDTO dto)
        {
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists) return NotFound("Employee not found.");

            var notification = new Notification
            {
                EmployeeId = dto.EmployeeId,
                Message = dto.Message,
                Type = dto.Type,
                SentAt = DateTime.UtcNow,
                IsRead = false,
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Ok(notification);
        }

        [HttpPut("MarkAsRead/{id}")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(notification);
        }

        [HttpDelete("DeleteNotification/{id}")]
        public async Task<ActionResult> DeleteNotification(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return Ok(notification);
        }
    }
}