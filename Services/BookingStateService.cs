using MCTicket.Models;

namespace MCTicket.Services
{
    //*14
    public class BookingStateService
    {
        public Trip? SelectedTrip { get; set; }
        public List<Seat> SelectedSeats { get; set; } = new();

        
        public void ClearBooking()
        {
            SelectedTrip = null;
            SelectedSeats.Clear();
        }
    }
}