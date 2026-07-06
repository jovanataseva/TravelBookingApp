using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payment/Details/5
        [Route("Payment/Confirmation/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var payment = await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b!.Trip)
                .FirstOrDefaultAsync(p => p.Id == id && p.Booking!.UserId == userId);
            
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payment/Create?bookingId=5
        public async Task<IActionResult> Create(int? bookingId)
        {
            if (bookingId == null)
                return RedirectToAction("Index", "Booking");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var booking = await _context.Bookings
                .Include(b => b.Trip)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);
            
            if (booking == null)
                return NotFound();

            if (booking.Payment != null)
            {
                TempData["Error"] = "This booking has already been paid for.";
                return RedirectToAction("Details", "Booking", new { id = booking.Id });
            }
            
            if (booking.Status == BookingStatus.Cancelled)
            {
                TempData["Error"] = "Cannot pay for a cancelled booking.";
                return RedirectToAction("Details", "Booking", new { id = booking.Id });
            }

            ViewBag.Booking = booking;
            ViewBag.Method = new SelectList(Enum.GetValues(typeof(PaymentMethod)));

            var payment = new Payment()
            {
                BookingId = booking.Id
            };
            
            return View(payment);
        }

        // POST: Payment/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Method,Notes,BookingId")] Payment payment)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var booking = await _context.Bookings
                .Include(b => b.Trip)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == payment.BookingId && b.UserId == userId);
            
            if (booking == null)
                return NotFound();

            if (booking.Payment != null)
            {
                TempData["Error"] = "This booking has already been paid for.";
                return RedirectToAction("Details", "Booking", new { id = booking.Id });
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Booking = booking;
                ViewBag.Method = new SelectList(Enum.GetValues(typeof(PaymentMethod)));
                return View(payment);
            }

            payment.Amount = booking.TotalPrice;
            payment.Status = PaymentStatus.Completed;
            payment.PaidAt = DateTime.UtcNow;
            payment.TransactionId = Guid.NewGuid().ToString();
            
            _context.Payments.Add(payment);

            booking.Status = BookingStatus.Confirmed;
            
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Payment successful! Your booking is now confirmed.";
            return RedirectToAction("Details", new { id = payment.Id });
        }
    }
}
