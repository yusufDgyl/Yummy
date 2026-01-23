using Yummy.WebUI.Dtos.Product;

namespace Yummy.WebUI.Dtos.Booking
{
	public class GetPagedBooking
	{
		public List<BookingDto> Data { get; set; }
		public int TotalCount { get; set; }
		public int Page { get; set; }
		public int PageSize { get; set; }
		public string? Sort { get; set; }
		public string? Search { get; set; }
	}
}
