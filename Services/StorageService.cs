using MCTicket.Data;
using MCTicket.Models;
using Microsoft.EntityFrameworkCore;

namespace MCTicket.Services
{
    public class StorageService
    {
        private readonly AppDbContext _context;

        public StorageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reservation>> GetReservationsAsync()
        {
            
            return await _context.Reservations
                .Include(r => r.Passengers)
                .Include(r => r.SavedTrip)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }

        public async Task SaveReservationAsync(Reservation newReservation)
        {
            
            if (newReservation.SavedTrip != null)
            {
                
                _context.Entry(newReservation.SavedTrip).State = EntityState.Unchanged;
            }

            _context.Reservations.Add(newReservation);
            await _context.SaveChangesAsync();
        }
    }
}