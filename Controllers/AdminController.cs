using AvioCompany.Enums;
using AvioCompany.Hubs;
using AvioCompany.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AvioCompany.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<UserHub> _hubContext;

        public AdminController(AppDbContext context, IHubContext<UserHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> CreateUser()
        {
            var roles = await _context.Roles
                .Select(r => new SelectListItem { Value = r.RoleId.ToString(), Text = r.RoleName })
                .ToListAsync();
            ViewBag.Roles = roles;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user)
        {
            if (!ModelState.IsValid)
            {
                var roles = await _context.Roles
                    .Select(r => new SelectListItem { Value = r.RoleId.ToString(), Text = r.RoleName })
                    .ToListAsync();
                ViewBag.Roles = roles;
                return View(user);
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelFlight(int flightId)
        {
            var flight = await _context.Flights
                .Include(f => f.Reservations)
                .FirstOrDefaultAsync(f => f.FlightId == flightId);

            if (flight == null) return NotFound();

            flight.IsActive = false;

           
            foreach (var res in flight.Reservations)
            {
                if (res.Status == ReservationStatusEnum.Pending.ToString())
                {
                    res.Status = ReservationStatusEnum.Denied.ToString();
                    flight.AvailableSeats += res.SeatCount;
                }
            }

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return Redirect(Request.Headers["Referer"].ToString());
        }

    }
}

