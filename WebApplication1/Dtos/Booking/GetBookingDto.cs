namespace Yummy.WebApi.Dtos.Booking
{
    public class GetBookingDto
    {
        public int BookingId { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingTime { get; set; }
        public int CountOfPeople { get; set; }
        public string Message { get; set; }
        public string BookingStatus { get; set; }
    }
}
