using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Stat;
using Yummy.WebApi.Dtos.YummyEvent;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        IGeneralService<AddChefDto, UpdateChefDto, GetChefDto> _chefService;
        IBookingService _bookingService;
        IGeneralService<AddYummyEventDto, UpdateYummyEventDto, GetYummyEventDto> _eventService;

        public StatsController(IGeneralService<AddYummyEventDto, UpdateYummyEventDto, GetYummyEventDto> eventService,
            IBookingService bookingService,
            IGeneralService<AddChefDto, UpdateChefDto, GetChefDto> chefService)
        {
            _eventService = eventService;
            _bookingService = bookingService;
            _chefService = chefService;
        }

        [HttpGet]
        public IActionResult GetStats()
        {
            var workersCount = _chefService.GetAll().Count();
            var bookingCount = _bookingService.GetBookingCount();
            var customerCount = _bookingService.GetCustomerCount();
            var eventCount = _eventService.GetAll().Count();


            

            return Ok(new GetStatDto
            {
                Workers = workersCount,
                Bookings = bookingCount,
                Customers = customerCount,
                Events = eventCount
            });
        }
    }
}
