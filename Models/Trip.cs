namespace MCTicket.Models
{
    
    public class Trip
    {
        
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Company { get; set; } = string.Empty;

        public string DepartureCity { get; set; } = string.Empty;

        public string ArrivalCity { get; set; } = string.Empty;

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public decimal Price { get; set; }

        public string BusType { get; set; } = string.Empty;

        public int TotalSeats { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string Duration
        {
            get
            {
                TimeSpan duration = ArrivalTime - DepartureTime;
                return $"{duration.Hours} saat {duration.Minutes} dakika";
            }
        }
    }
}