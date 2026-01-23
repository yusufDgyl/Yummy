using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Entities;
using Yummy.WebApi.PagingFilteringSorting;

namespace Yummy.WebApi.Interfaces
{
	public interface IBookingService
	{
		public int GetBookingCount();
		public int GetCustomerCount();
		public int GetPendingBookingsCount();
		public int GetApprovedBookingsCount();
		public List<BookingChartDto> GetBookingStats();
		public Result<Booking> FilteredSortedItems(int page, int pageSize, string? sort, string? search);
		public string ChangeStatus(int id, ChangeBookingStatusDto dto);

    }
}
