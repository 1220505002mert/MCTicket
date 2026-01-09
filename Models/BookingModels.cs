using System.ComponentModel.DataAnnotations;

namespace MCTicket.Models
{
    
    public enum Gender { K, E, B }

    
    public enum SeatStatus { Available, Selected, Booked }

    
    public class Seat
    {
        public int SeatNumber { get; set; }
        public string Label => SeatNumber.ToString();
        public SeatStatus Status { get; set; } = SeatStatus.Available;
        public Gender Gender { get; set; } = Gender.B;
        public bool IsAisle { get; set; } = false; 
        public bool IsSpacer { get; set; } = false; 
        public int? AdjacentSeatNumber { get; set; }
    }

    //*13
    public class PassengerInfo
    {

        public int Id { get; set; }

        
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad çok uzun.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad çok uzun.")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "TC Kimlik Numarası zorunludur.")]
        [RegularExpression(@"^[1-9]{1}[0-9]{9}[02468]{1}$", ErrorMessage = "Geçerli bir TC Kimlik No giriniz.")]
        public string TCKimlik { get; set; } = "";

       
        public Seat SelectedSeat { get; set; } = new();
    }
}