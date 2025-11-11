namespace Yummy.WebApi.Dtos.Booking
{
    public class BookingChartDto
    {
        public string Month { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Canceled { get; set; }
    }
}
