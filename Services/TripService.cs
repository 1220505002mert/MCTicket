using MCTicket.Data;
using MCTicket.Models;
using Microsoft.EntityFrameworkCore;

namespace MCTicket.Services
{
    public class TripService
    {
        private readonly AppDbContext _context;

        public TripService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trip>> GetAllTripsAsync()
        {
            
            return await _context.Trips.ToListAsync();
        }

        public async Task<List<Trip>> SearchTripsAsync(string departureCity, string arrivalCity, DateTime date)
        {
            var searchDate = date.Date;

            
            return await _context.Trips
                .Where(t =>
                    t.DepartureCity == departureCity &&
                    t.ArrivalCity == arrivalCity &&
                    t.DepartureTime.Date == searchDate)
                .ToListAsync();
        }

        public async Task<Trip?> GetTripByIdAsync(string id)
        {
            return await _context.Trips.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<string>> GetCitiesAsync()
        {
            
            var departureCities = await _context.Trips.Select(t => t.DepartureCity).Distinct().ToListAsync();
            var arrivalCities = await _context.Trips.Select(t => t.ArrivalCity).Distinct().ToListAsync();

            return departureCities
                .Union(arrivalCities)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
}