using MamaUthen.Data;
using MamaUthen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MamaUthen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusRouteController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BusRouteController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/busroute (Public - everyone can see routes)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var routes = await _db.BusRoutes.ToListAsync();
            return Ok(routes);
        }

        // GET: api/busroute/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound("Route not found");
            return Ok(route);
        }

        // GET: api/busroute/search?from=Dhaka&to=Chittagong
        [HttpGet("search")]
        public async Task<IActionResult> Search(string from, string to)
        {
            var routes = await _db.BusRoutes
                .Where(r => r.From.Contains(from) && r.To.Contains(to))
                .ToListAsync();

            if (!routes.Any()) return NotFound("No routes found");
            return Ok(routes);
        }

        // POST: api/busroute (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create(BusRoute route)
        {
            _db.BusRoutes.Add(route);
            await _db.SaveChangesAsync();
            return Ok(route);
        }

        // PUT: api/busroute/5 (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(int id, BusRoute updated)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound("Route not found");

            route.BusName = updated.BusName;
            route.From = updated.From;
            route.To = updated.To;
            route.DepartureTime = updated.DepartureTime;
            route.ArrivalTime = updated.ArrivalTime;
            route.Price = updated.Price;
            route.TotalSeats = updated.TotalSeats;
            route.AvailableSeats = updated.AvailableSeats;

            await _db.SaveChangesAsync();
            return Ok(route);
        }

        // DELETE: api/busroute/5 (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound("Route not found");

            _db.BusRoutes.Remove(route);
            await _db.SaveChangesAsync();
            return Ok("Route deleted");
        }
    }
}