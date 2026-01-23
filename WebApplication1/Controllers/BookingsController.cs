using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        IGeneralService<AddBookingDto, UpdateBookingDto, GetBookingDto> _generalService;
        IBookingService _bookingService;

		public BookingsController(IGeneralService<AddBookingDto, UpdateBookingDto, GetBookingDto> generalService, IBookingService bookingService)
		{
			_generalService = generalService;
			_bookingService = bookingService;
		}
		[HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_generalService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_generalService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddBookingDto addFeatureDto)
        {
            _generalService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateBookingDto updateFeatureDto, int id)
        {
            _generalService.Update(updateFeatureDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _generalService.Delete(id);
            return Ok("Silme başarılı");
        }

		// Toplam rezervasyonlar
		[HttpGet("GetBookingCount")]
		public ActionResult GetReservationCount()
		{
			return Ok(_bookingService.GetBookingCount());
		}

		// Toplam Müşteriler
		[HttpGet("GetCustomerCount")]
		public ActionResult GetCustomerCount()
		{
			return Ok(_bookingService.GetCustomerCount());
		}

		// Toplam Onay Bekleyen Rezervasyonlar
		[HttpGet("GetPendingBookingsCount")]
		public ActionResult GetPendingBookingsCount()
		{
			return Ok(_bookingService.GetPendingBookingsCount());
		}
        
        // Toplam Onaylanan Rezervasyonlar
		[HttpGet("GetApprovedBookingsCount")]
		public ActionResult GetApprovedBookingsCount()
		{
			return Ok(_bookingService.GetApprovedBookingsCount());
		}

        // Toplam Onaylanan Rezervasyonlar
        [HttpGet("GetBookingStats")]
        public ActionResult GetBookingStats()
        {
            return Ok(_bookingService.GetBookingStats());
        }
        [HttpGet("GetPaged")]
        public IActionResult GetPaged(int page , int pageSize , string? sort , string? search)
        {
            return Ok(_bookingService.FilteredSortedItems(page, pageSize, sort, search));   
        }
        [HttpPut("ChangeStatus/{id}")]
        public IActionResult ChangeStatus(int id, ChangeBookingStatusDto dto)
        { 
            return Ok(_bookingService.ChangeStatus(id,dto));
        }
    }
}
