using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Booking
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var bookings = await _context.Bookings
                .Include(b => b.Trip)
                .ThenInclude(t => t!.TripCategory)
                .Include(b => b.Payment)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();
            
            return View(bookings);
        }

        // GET: Booking/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var booking = await _context.Bookings
                .Include(b => b.Trip)
                .ThenInclude(t => t!.TripCategory)
                .Include(b => b.User)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Booking/Create?tripId=5
        public async Task<IActionResult> Create(int? tripId)
        {
            if (tripId == null)
                return RedirectToAction("Index", "Trip");
            
            var trip = await _context.Trips
                .Include(t => t.TripCategory)
                .Include(t => t.Bookings)
                .FirstOrDefaultAsync(t => t.Id == tripId && t.IsActive);

            if (trip == null)
                return NotFound();

            if (trip.IsSoldOut)
            {
                TempData["Error"] = "Sorry, this trip is sold out.";
                return RedirectToAction("Details", "Trip", new { id = tripId });
            }
            
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            ViewBag.Trip = trip;
            var booking = new Booking()
            {
                TripId = trip.Id,
                ContactEmail = email ?? string.Empty
            };

            return View(booking);
        }

        // POST: Booking/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NumberOfPeople,ContactPhone,ContactEmail,TripId")] Booking booking)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var trip = await _context.Trips
                .Include(t => t.Bookings)
                .FirstOrDefaultAsync(t => t.Id == booking.TripId);
            
            if (trip == null)
                return NotFound();

            if (booking.NumberOfPeople > trip.AvailableSeats)
            {
                ModelState.AddModelError("NumberOfPeople", $"Only {trip.AvailableSeats} seats are available.");
            }

            if (ModelState.IsValid)
            {
                booking.UserId = userId!;
                booking.BookedAt = DateTime.UtcNow;
                booking.Status = BookingStatus.Pending;
                
                _context.Add(booking);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Booking created successfully! Please proceed to payment.";
                return RedirectToAction("Details", new { id = booking.Id });
            }

            ViewBag.Trip = trip;
            return View(booking);
        }
        
        // POST: Booking/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
            
            if (booking == null)
                return NotFound();
            
            if (booking.Status == BookingStatus.Confirmed)
            {
                TempData["Error"] = "Confirmed bookings cannot be cancelled. Please contact support.";
                RedirectToAction("Details", new { id });
            }
            
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Booking cancelled successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
