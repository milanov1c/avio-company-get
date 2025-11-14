using AvioCompany.Hubs;
using AvioCompany.Models;
using AvioCompany.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AvioCompany.Controllers
{
    [Authorize(Roles = "Administrator,Agent,Visitor")]
    public class FlightsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<FlightHub> _hubContext;

        public FlightsController(AppDbContext context, IHubContext<FlightHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index(DestinationEnum? from = null, DestinationEnum? to = null, bool directOnly = false)
        {
            var flights = _context.Flights
                .Include(f => f.Department)
                .Include(f => f.Arrival)
                .AsQueryable();

            if (from != null)
                flights = flights.Where(f => f.DepartmentId == (int)from);

            if (to != null)
                flights = flights.Where(f => f.ArrivalId == (int)to);

            if (directOnly)
                flights = flights.Where(f => f.NumberOfStops == 0);

            flights = flights.Where(f => f.AvailableSeats > 0 && f.IsActive);

            return View(await flights.ToListAsync());
        }

        [Authorize(Roles = "Administrator,Agent")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Destinations = _context.Destinations.ToList();
            return View();
        }

        [Authorize(Roles = "Administrator,Agent")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Flight flight)
        {
            flight.AgentId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    var key = entry.Key; 
                    var errors = entry.Value.Errors;
                    foreach (var error in errors)
                    {
                        Console.WriteLine($"Field: {key}, Error: {error.ErrorMessage}");
                    }
                }
                ViewBag.Destinations = await _context.Destinations.ToListAsync();
                return View(flight);
            }

            flight.AvailableSeats = flight.TotalSeats;
            flight.IsActive = true;
            flight.AgentId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Visitor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int flightId, int seats)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var flight = await _context.Flights.FindAsync(flightId);

            if (flight == null) return NotFound();
            if (flight.FlightDate < DateTime.Now.AddDays(3))
                return BadRequest("Cannot reserve flight less than 3 days before departure.");
            if (flight.AvailableSeats < seats)
                return BadRequest("Not enough seats available.");

            flight.AvailableSeats -= seats;

            var reservation = new Reservation
            {
                FlightId = flightId,
                UserId = userId,
                SeatCount = seats,
                ReservationDate = DateTime.Now,
                Status = ReservationStatusEnum.Pending.ToString()
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator,Agent")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int flightId)
        {
            var flight = await _context.Flights.FindAsync(flightId);
            if (flight == null) return NotFound();

            flight.IsActive = false;
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate");

            return RedirectToAction(nameof(Index));
        }
    }
}
