using System.ComponentModel.DataAnnotations;

namespace MCTicket.Models
{
   
    public class Reservation
    {
        [Key]
        public string PNR { get; set; } = "";

        public string TripId { get; set; } = "";
        public DateTime ReservationDate { get; set; }

        public Trip? SavedTrip { get; set; }
        public List<PassengerInfo> Passengers { get; set; } = new();
    }
}