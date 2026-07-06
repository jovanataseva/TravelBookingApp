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
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Review/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int tripId, string title, int rating, string comment)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.Id == tripId);
            
            if (trip == null)
                return NotFound();
            
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.TripId == tripId && r.UserId == userId);

            if (existingReview != null)
            {
                TempData["Error"] = "You have already reviewed this trip.";
                return RedirectToAction("Details", "Trip", new { id = tripId });
            }

            var confirmedBooking = await _context.Bookings
                .AnyAsync(b => b.TripId == tripId && b.UserId == userId && b.Status == BookingStatus.Confirmed);

            if (!confirmedBooking)
            {
                TempData["Error"] = "You can review trips you have completed a confirmed booking for.";
                return RedirectToAction("Details", "Trip", new { id = tripId });
            }

            if (string.IsNullOrEmpty(title) || string.IsNullOrWhiteSpace(comment) || rating < 1 || rating > 5)
            {
                TempData["Error"] = "Please fill in all fields with a valid rating (1-5).";
                return RedirectToAction("Details", "Trip", new { id = tripId });
            }

            var review = new Review()
            {
                TripId = tripId,
                UserId = userId!,
                Title = title,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };
            
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Your review has been posted. Thank you!";
            return RedirectToAction("Details", "Trip", new { id = tripId });
        }

        // POST: Review/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string title, int rating, string comment)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return NotFound();
            if (review.UserId != userId)
                return Forbid();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(comment) || rating < 1 || rating > 5)
            {
                TempData["Error"] = "Please fill in all fields with a valid rating (1-5).";
                return RedirectToAction("Details", "Trip", new { id = review.TripId });
            }
            
            review.Title = title;
            review.Rating = rating;
            review.Comment = comment;
            
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Your review has been updated.";
            return RedirectToAction("Details", "Trip", new { id = review.TripId });
        }

        // POST: Review/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId =  User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var review = await _context.Reviews.FindAsync(id);
            
            if (review == null)
                return NotFound();
            
            if (review.UserId != userId)
                return Forbid();
            
            int tripId = review.TripId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Your review has been deleted.";
            return RedirectToAction("Details", "Trip", new { id = tripId });
        }
    }
}
