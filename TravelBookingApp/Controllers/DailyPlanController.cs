using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DailyPlanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DailyPlanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: DailyPlan/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int tripId, string title, string description, MealPlanType mealPlan, AccommodationType accommodation)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
            {
                TempData["ErrorDailyPlan"] = "Title and Description are required for a daily plan.";
                return RedirectToAction("Details", "Trip", new { id = tripId });
            }

            int? maxDay = await _context.DailyPlans
                .Where(d => d.TripId == tripId)
                .Select(d => (int?)d.DayNumber)
                .MaxAsync();

            int nextDayNumber = (maxDay ?? 0) + 1;

            var dailyPlan = new DailyPlan()
            {
                TripId = tripId,
                DayNumber = nextDayNumber,
                Title = title,
                Description = description,
                MealPlan = mealPlan,
                Accommodation = accommodation
            };
            
            _context.DailyPlans.Add(dailyPlan);
            await _context.SaveChangesAsync();
            
            TempData["SuccessDailyPlan"] = "Daily plan added successfully.";
            return RedirectToAction("Details", "Trip", new { id = tripId });
        }

        // POST: DailyPlan/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string title, string description, MealPlanType mealPlan, AccommodationType accommodation, int dayNumber)
        {
            var dailyPlan = await _context.DailyPlans.FindAsync(id);
            if (dailyPlan == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
            {
                TempData["ErrorDailyPlan"] = "Title and Description are required for a daily plan.";
                return RedirectToAction("Details", "Trip", new { id = dailyPlan.TripId });
            }
            
            dailyPlan.Title = title;
            dailyPlan.Description = description;
            dailyPlan.MealPlan = mealPlan;
            dailyPlan.Accommodation = accommodation;
            dailyPlan.DayNumber = dayNumber;
            
            await _context.SaveChangesAsync();
            
            TempData["SuccessDailyPlan"] = "Daily plan updated successfully.";
            return RedirectToAction("Details", "Trip", new { id = dailyPlan.TripId });
        }

        // POST: DailyPlan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dailyPlan = await _context.DailyPlans.FindAsync(id);
            if (dailyPlan == null)
                return NotFound();
            
            int tripId = dailyPlan.TripId;
            
            _context.DailyPlans.Remove(dailyPlan);
            await _context.SaveChangesAsync();
            
            TempData["SuccessDailyPlan"] = "Daily plan deleted successfully.";
            return RedirectToAction("Details", "Trip", new { id = tripId });
        }
    }
}
