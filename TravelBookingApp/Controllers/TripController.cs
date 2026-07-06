using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TripController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Trip
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search, int? destinationId, int? categoryId, decimal? minPrice, decimal? maxPrice, DateTime? departureDate)
        {
            var searchLower = search?.ToLower();
            var trips = await _context.Trips.Include(t => t.Hotel).Include(t => t.TripCategory)
                .Include(t => t.Bookings)
                .Include(t => t.TripDestinations)
                .Include(t => t.DailyPlans)
                .Include(t => t.Reviews)
                .Where(t => (
                    (searchLower == null || t.Title.ToLower().Contains(searchLower)
                     || t.TripDestinations.Any(td => td.Destination !=null && td.Destination.City.ToLower().Contains(searchLower))
                     || t.TripDestinations.Any(td => td.Destination !=null && td.Destination.Country.ToLower().Contains(searchLower))) &&
                    (destinationId == null || t.TripDestinations.Any(td => td.DestinationId == destinationId)) &&
                    (categoryId == null || t.TripCategoryId == categoryId) &&
                    (minPrice == null || t.Price >= minPrice) &&
                    (maxPrice == null || t.Price <= maxPrice) &&
                    (departureDate == null || t.DepartureDate.Date >= departureDate.Value.Date) &&
                    (t.IsActive)))
                .ToListAsync();

            ViewBag.search = search;
            var categories = await _context.TripCategories.ToListAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
            ViewBag.minPrice = minPrice;
            ViewBag.maxPrice = maxPrice;
            ViewBag.departureDate = departureDate?.ToString("yyyy-MM-dd");

            var destination = await _context.Destinations.FindAsync(destinationId);
            ViewBag.FilteredDestination = destination;
            
            return View(trips);
        }

        // GET: Trip/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips
                .Include(t => t.Hotel)
                .ThenInclude(h => h!.Destination)
                .Include(t => t.TripCategory)
                .Include(t => t.Bookings)
                .Include(t => t.TripDestinations)
                .ThenInclude(td => td.Destination)
                .Include(t => t.DailyPlans.OrderBy(d => d.DayNumber))
                .Include(t => t.Reviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trip == null)
            {
                return NotFound();
            }
            
            var selectedDestinationIds = trip.TripDestinations
                .Select(td => td.DestinationId)
                .ToList();
            
            ViewBag.Hotels = await _context.Hotels.ToListAsync();
            ViewBag.Destinations = await _context.Destinations.ToListAsync();
            ViewBag.SelectedDestinationIds = selectedDestinationIds;

            return View(trip);
        }

        // GET: Trip/Create
        public IActionResult Create()
        {
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name");
            ViewData["TripCategoryId"] = new SelectList(_context.TripCategories, "Id", "Name");
            ViewBag.Destinations = _context.Destinations.ToList();
            ViewBag.Features = Enum.GetValues<TripFeatures>().ToList();
            return View();
        }

        // POST: Trip/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,ImageUrl,DepartureDate,ReturnDate,Price,Capacity,IsActive,IsFeatured,TripCategoryId,HotelId")] Trip trip, int[] destinationIds, List<TripFeatures>? includes)
        {
            if (ModelState.IsValid)
            {
                trip.Includes = includes != null ? string.Join(",",includes) : string.Empty;
                _context.Add(trip);
                await _context.SaveChangesAsync();

                if (!destinationIds.IsNullOrEmpty())
                {
                    foreach (var destinationId in destinationIds.Distinct())
                    {
                        var tripDestination = new TripDestination()
                        {
                            TripId = trip.Id,
                            DestinationId = destinationId
                        };
                        _context.TripDestinations.Add(tripDestination);
                    }
                }

                int numberOfDailyPlans = trip.DurationDays;
                if (numberOfDailyPlans < 1)
                    numberOfDailyPlans = 1;

                for (int i = 1; i <= numberOfDailyPlans; i++)
                {
                    var dailyPlan = new DailyPlan()
                    {
                        TripId = trip.Id,
                        DayNumber = i,
                        Title = string.Empty,
                        Description = string.Empty,
                        MealPlan = MealPlanType.NoMeals,
                        Accommodation = AccommodationType.Hotel
                    };
                    _context.DailyPlans.Add(dailyPlan);
                }
                
                await _context.SaveChangesAsync();

                return RedirectToAction("AddDailyPlans", new { id = trip.Id });
            }
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", trip.HotelId);
            ViewData["TripCategoryId"] = new SelectList(_context.TripCategories, "Id", "Name", trip.TripCategoryId);
            ViewBag.Destinations = _context.Destinations.ToList();
            ViewBag.Features = Enum.GetValues<TripFeatures>().ToList();

            return View(trip);
        }
        
        // GET: Trip/AddDailyPlans/5
        public async Task<IActionResult> AddDailyPlans(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Hotel)
                .Include(t => t.DailyPlans.OrderBy(d => d.DayNumber))
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
                return NotFound();

            return View(trip);
        }

        // POST: Trip/AddDailyPlans/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDailyPlans(int id, List<int> dailyPlanId, List<string> title, List<string> description, List<MealPlanType> mealPlan, List<AccommodationType> accommodation)
        {
            var trip = await _context.Trips
                .Include(t => t.DailyPlans)
                .FirstOrDefaultAsync(t => t.Id == id);

            for (int i = 0; i < dailyPlanId.Count; i++)
            {
                var dailyPlan = trip.DailyPlans.FirstOrDefault(d => d.Id == dailyPlanId[i]);
                if (dailyPlan == null)
                    continue;

                dailyPlan.Title = string.IsNullOrWhiteSpace(title[i]) ? string.Empty : title[i];
                dailyPlan.Description = string.IsNullOrWhiteSpace(description[i]) ? string.Empty : description[i];
                dailyPlan.MealPlan = mealPlan[i];
                dailyPlan.Accommodation = accommodation[i];
            }
            await _context.SaveChangesAsync();
            
            TempData["SuccessDailyPlan"] = "Daily plan saved successfully.";
            return RedirectToAction("Details", "Trip", new { id = trip.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignHotel(int tripId, int hotelId)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            
            if (trip == null)
                return NotFound();

            trip.HotelId = hotelId;
            
            _context.SaveChanges();
            
            TempData["SuccessHotel"] = "Hotel saved successfully.";
            return RedirectToAction("Details", new { id = tripId });
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveHotel(int tripId)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            
            if (trip == null)
                return NotFound();

            trip.HotelId = null;
            
            _context.SaveChanges();
            
            TempData["SuccessHotel"] = "Hotel removed successfully.";
            return RedirectToAction("Details", new { id = tripId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDestination(int tripId, List<int>? destinationIds)
        {
            if (destinationIds != null)
            {
                foreach (var destId in destinationIds)
                {
                    var tripDest = await _context.TripDestinations
                        .AnyAsync(td => td.TripId == tripId && td.DestinationId == destId);

                    if (!tripDest)
                    {
                        var newTd = new TripDestination()
                        {
                            TripId = tripId,
                            DestinationId = destId
                        };

                        _context.TripDestinations.Add(newTd);
                    }
                }

                var removedTripDest = await _context.TripDestinations
                    .Where(td => td.TripId == tripId && !destinationIds.Contains(td.DestinationId))
                    .ToListAsync();

                _context.TripDestinations.RemoveRange(removedTripDest);
            }

            await _context.SaveChangesAsync();
            
            TempData["SuccessDestination"] = "Destination(s) saved successfully.";
            
            return RedirectToAction("Details", new { id = tripId });
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAllDestinations(int tripId)
        {
            var tripDests = await  _context.TripDestinations
                .Where(td => td.TripId == tripId)
                .ToListAsync();
            
            _context.TripDestinations.RemoveRange(tripDests);

            await _context.SaveChangesAsync();
            
            TempData["SuccessDestination"] = "Destination(s) removed successfully.";
            
            return RedirectToAction("Details", new { id = tripId });
        }

        // GET: Trip/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips
                .Include(t => t.TripDestinations)
                .FirstOrDefaultAsync(t => t.Id == id);
            
            if (trip == null)
            {
                return NotFound();
            }

            var selectedDestinationIds = trip.TripDestinations
                .Select(td => td.DestinationId)
                .ToList();
            
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", trip.HotelId);
            ViewData["TripCategoryId"] = new SelectList(_context.TripCategories, "Id", "Name", trip.TripCategoryId);
            // ViewData["Destinations"] = new SelectList(_context.Destinations, "Id", "City", selectedDestinationIds);
            ViewBag.Destinations = _context.Destinations;
            ViewBag.SelectedDestinationIds = selectedDestinationIds;
            ViewBag.Features = Enum.GetValues<TripFeatures>().ToList();

            return View(trip);
        }

        // POST: Trip/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,ImageUrl,DepartureDate,ReturnDate,Price,Capacity,IsActive,IsFeatured,TripCategoryId,HotelId")] Trip trip, List<int>?destinationIds, List<TripFeatures>? includes)
        {
            if (id != trip.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                trip.Includes = includes != null ? string.Join(",",includes) : string.Empty;
                try
                {
                    _context.Update(trip);

                    var existingTripDestinations = _context.TripDestinations.Where(td => td.TripId == id);
                    _context.TripDestinations.RemoveRange(existingTripDestinations);

                    if (destinationIds != null)
                    {
                        foreach (var destinationId in destinationIds)
                        {
                            var tripDestination = new TripDestination()
                            {
                                TripId = id,
                                DestinationId = destinationId
                            };
                            _context.TripDestinations.Add(tripDestination);
                        }
                        
                        var removedTripDest = await _context.TripDestinations
                            .Where(td => td.TripId == id && !destinationIds.Contains(td.DestinationId))
                            .ToListAsync();
            
                        _context.TripDestinations.RemoveRange(removedTripDest);
                    }
                    
                    await _context.SaveChangesAsync();

                    await SyncDailyPlans(trip);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TripExists(trip.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("AddDailyPlans", new { id = trip.Id });
            }
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", trip.HotelId);
            ViewData["TripCategoryId"] = new SelectList(_context.TripCategories, "Id", "Name", trip.TripCategoryId);
            // ViewData["Destinations"] = new SelectList(_context.Destinations, "Id", "City", destinationIds);
            ViewBag.Destinations = _context.Destinations;
            ViewBag.Features = Enum.GetValues<TripFeatures>().ToList();
            
            return View(trip);
        }

        private async Task SyncDailyPlans(Trip trip)
        {
            int numberOfDailyPlans = trip.DurationDays;
            if (numberOfDailyPlans < 1)
                numberOfDailyPlans = 1;

            var existingDailyPlans = await _context.DailyPlans
                .Where(d => d.TripId == trip.Id)
                .OrderBy(d => d.DayNumber)
                .ToListAsync();
            
            int previousNumDailyPlans = existingDailyPlans.Count;

            if (previousNumDailyPlans < numberOfDailyPlans)
            {
                for (int i = previousNumDailyPlans + 1; i <= numberOfDailyPlans; i++)
                {
                    var dailyPlan = new DailyPlan()
                    {
                        TripId = trip.Id,
                        DayNumber = i,
                        Title = string.Empty,
                        Description = string.Empty,
                        MealPlan = MealPlanType.NoMeals,
                        Accommodation = AccommodationType.Hotel
                    };
                    _context.DailyPlans.Add(dailyPlan);
                }
                await _context.SaveChangesAsync();
            }
            else if (previousNumDailyPlans > numberOfDailyPlans)
            {
                var removedDailyPlans = existingDailyPlans.Where(d => d.DayNumber > numberOfDailyPlans);
                _context.DailyPlans.RemoveRange(removedDailyPlans);
                await _context.SaveChangesAsync();
            }
        }

        // POST: Trip/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TripExists(int id)
        {
            return _context.Trips.Any(e => e.Id == id);
        }
    }
}
