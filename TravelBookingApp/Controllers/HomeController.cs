using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var featuredTrips = await _context.Trips
            .Include(t => t.TripCategory)
            .Include(t => t.Hotel)
            .Include(t => t.Reviews)
            .Include(t => t.Bookings)
            .Where(t => t.IsFeatured && t.IsActive)
            .Take(6)
            .ToListAsync();
            
        var featuredDestinations = await _context.Destinations
            .Where(d => d.IsFeatured)
            .Take(3)
            .ToListAsync();
            
        var categories = await _context.TripCategories
            .Include(c => c.Trips)
            .ToListAsync();
            
        ViewBag.FeaturedTrips = featuredTrips;
        ViewBag.FeaturedDestinations = featuredDestinations;
        ViewBag.Categories = categories;
            
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}