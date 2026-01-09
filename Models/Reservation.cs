namespace MCTicket.Models
{
   
    public class Reservation
    {
        public string PNR { get; set; } = "";
        public string TripId { get; set; } = "";
        public DateTime ReservationDate { get; set; }

        public Trip? SavedTrip { get; set; }
        public List<PassengerInfo> Passengers { get; set; } = new();
    }
}