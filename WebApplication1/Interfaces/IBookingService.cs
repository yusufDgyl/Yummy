using Yummy.WebApi.Dtos.Booking;

namespace Yummy.WebApi.Interfaces
{
	public interface IBookingService
	{
		public int GetBookingCount();
		public int GetCustomerCount();
		public int GetPendingBookingsCount();
		public int GetApprovedBookingsCount();
		public List<BookingChartDto> GetBookingStats();

    }
}
