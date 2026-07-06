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
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Hotel
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search, int? destinationId, int?minStars)
        {
            var hotels = await _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Trips)
                .Where(h =>
                    (search == null || h.Name.Contains(search) || h.Address.Contains(search)) &&
                    (destinationId == null || h.DestinationId == destinationId) &&
                    (minStars == null || (int)h.Stars >= minStars))
                .ToListAsync();

            ViewBag.Destinations = new SelectList(_context.Destinations, "Id", "City", destinationId);
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentDestinationId = destinationId;
            ViewBag.CurrentMinStars = minStars;
            
            return View(hotels);
        }

        // GET: Hotel/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id, int? tripId, string source)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel = await _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Trips)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hotel == null)
            {
                return NotFound();
            }

            ViewBag.Source = source;
            if (tripId != null)
                ViewBag.TripId = tripId;

            return View(hotel);
        }

        // GET: Hotel/Create
        public IActionResult Create()
        {
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "City");
            ViewBag.AllAmenities = Enum.GetValues<HotelAmenity>();
            return View();
        }

        // POST: Hotel/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Address,Stars,Description,ImageUrl,PricePerNight,DestinationId")] Hotel hotel, List<HotelAmenity> amenities)
        {
            if (ModelState.IsValid)
            {
                hotel.Amenities = string.Join(",", amenities);
                _context.Add(hotel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "City", hotel.DestinationId);
            ViewBag.AllAmenities = Enum.GetValues<HotelAmenity>();
            return View(hotel);
        }

        // GET: Hotel/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "City", hotel.DestinationId);
            ViewBag.AllAmenities = Enum.GetValues<HotelAmenity>();
            ViewBag.SelectedAmenities = hotel.AmenitiesList;
            return View(hotel);
        }

        // POST: Hotel/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,Stars,Description,ImageUrl,PricePerNight,DestinationId")] Hotel hotel, List<HotelAmenity> amenities)
        {
            if (id != hotel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    hotel.Amenities = string.Join(",", amenities);
                    _context.Update(hotel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HotelExists(hotel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DestinationId"] = new SelectList(_context.Destinations, "Id", "City", hotel.DestinationId);
            ViewBag.AllAmenities = Enum.GetValues<HotelAmenity>();
            ViewBag.SelectedAmenities = amenities;
            return View(hotel);
        }
        
        // POST: Hotel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HotelExists(int id)
        {
            return _context.Hotels.Any(e => e.Id == id);
        }
    }
}
