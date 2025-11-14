using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using AvioCompany.Models;
using AvioCompany.Enums;
using AvioCompany.Hubs;
using Microsoft.AspNetCore.Authorization;

namespace AvioCompany.Controllers
{
    
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<FlightHub> _hubContext;

        public ReservationsController(AppDbContext context, IHubContext<FlightHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> AllReservations()
        {
            var agentId = int.Parse(User.FindFirst("UserId").Value);

            var reservations = await _context.Reservations
                .Include(r => r.Flight)
                    .ThenInclude(f => f.Department)
                .Include(r => r.Flight)
                    .ThenInclude(f => f.Arrival)
                .Include(r => r.User)
                .Where(r => r.Flight.AgentId == agentId && r.Status == ReservationStatusEnum.Pending.ToString())
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> MyReservations()
        {
            if (!User.IsInRole("Visitor"))
                return Forbid(); 

            var userId = int.Parse(User.FindFirst("UserId").Value);

            var reservations = await _context.Reservations
                .Include(r => r.Flight)
                    .ThenInclude(f => f.Department)
                .Include(r => r.Flight)
                    .ThenInclude(f => f.Arrival)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return View(reservations);
        }

        [Authorize(Roles = "Agent")]
        [HttpPost]
        public async Task<IActionResult> Approve([FromBody] ApproveReservationModel model)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Flight)
                .FirstOrDefaultAsync(r => r.ReservationId == model.ReservationId);

            if (reservation == null) return NotFound("Reservation not found");

            if (reservation.Flight == null || !reservation.Flight.IsActive)
            {
                reservation.Status = ReservationStatusEnum.Denied.ToString();
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("ReceiveUpdate");
                return BadRequest("Flight was cancelled, reservation denied");
            }

            reservation.Status = model.Approved ? ReservationStatusEnum.Accepted.ToString() : ReservationStatusEnum.Denied.ToString();

            if (!model.Approved)
                reservation.Flight.AvailableSeats += reservation.SeatCount;

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return Ok();
        }
    }


    public class ApproveReservationModel
    {
        public int ReservationId { get; set; }
        public bool Approved { get; set; }
    }
}
