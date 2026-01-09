using MCTicket.Models;
using System.Net.Http.Json;

namespace MCTicket.Services
{
   
    public class TripService
    {
        private readonly HttpClient _httpClient;

        
        private List<Trip>? _trips;

        //*1

        public TripService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

      //*2
        private async Task<List<Trip>> GetAllTripsAsync()
        {
            if (_trips == null)
            {
                
                var response = await _httpClient.GetFromJsonAsync<List<Trip>>("data/trips.json");

                //*3
                _trips = response ?? new List<Trip>();
            }
            return _trips;
        }

        
        public async Task<List<Trip>> SearchTripsAsync(string departureCity, string arrivalCity, DateTime date)
        {
            var allTrips = await GetAllTripsAsync();

            
            var searchDate = date.Date;

            return allTrips
                .Where(t =>
                    t.DepartureCity.Equals(departureCity, StringComparison.OrdinalIgnoreCase) &&
                    t.ArrivalCity.Equals(arrivalCity, StringComparison.OrdinalIgnoreCase) &&
                    t.DepartureTime.Date == searchDate)
                .ToList();
        }

       
        public async Task<Trip?> GetTripByIdAsync(string id)
        {
            var allTrips = await GetAllTripsAsync();
            return allTrips.FirstOrDefault(t => t.Id == id);
        }

        
        public async Task<List<string>> GetCitiesAsync()
        {
            var allTrips = await GetAllTripsAsync();

            var departureCities = allTrips.Select(t => t.DepartureCity);
            var arrivalCities = allTrips.Select(t => t.ArrivalCity);

            return departureCities
                .Union(arrivalCities) 
                .Distinct()           
                .OrderBy(city => city)  
                .ToList();
        }
    }
}