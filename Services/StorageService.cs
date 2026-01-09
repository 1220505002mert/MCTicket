using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage; 
using MCTicket.Models;
using System.Text.Json;

namespace MCTicket.Services
{
    
    public class StorageService
    {

        //**15
        private readonly ProtectedLocalStorage _localStorage;
        private const string ReservationKey = "MCTICKET_ALL_RESERVATIONS";

        public StorageService(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        //*17 

        public async Task<List<Reservation>> GetReservationsAsync()
        {
            try
            {
                var result = await _localStorage.GetAsync<List<Reservation>>(ReservationKey);
                return result.Success && result.Value != null ? result.Value : new List<Reservation>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LocalStorage okuma hatası: {ex.Message}");
                return new List<Reservation>();
            }
        }

        //**16
        public async Task SaveReservationAsync(Reservation newReservation)
        {
           
            var allReservations = await GetReservationsAsync();

          
            allReservations.Add(newReservation);

            
            await _localStorage.SetAsync(ReservationKey, allReservations);
        }
    }
}