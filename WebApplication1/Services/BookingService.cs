using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class BookingService : IGeneralService<AddBookingDto, UpdateBookingDto, GetBookingDto> , IBookingService
    {
        IGenericRepository<Booking> _repo;
        IMapper _mapper;

        public BookingService(IGenericRepository<Booking> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddBookingDto entity)
        {
            var featureEntity = _mapper.Map<Booking>(entity);
            _repo.Add(featureEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }

        public List<GetBookingDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetBookingDto>>(featureList);
            return featureDtoList;
        }

        public GetBookingDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetBookingDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateBookingDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
        public int GetBookingCount() // Toplam Rezervasyon sayısını döndürüyorum.
        {
            var query = _repo.GetAllQueryable();
            var reservationCount = query.Count();
            return reservationCount;
        }
		public int GetCustomerCount() // Toplam Müşteri sayısını döndürüyorum.
		{
			var query = _repo.GetAllQueryable();
			var costumerCount = query.Sum(c => c.CountOfPeople);
			return costumerCount;
		}
        public int GetPendingBookingsCount() // Toplam Onay bekleyen rezervasyon sayısını döndürüyorum.
		{
			var query = _repo.GetAllQueryable();
            var pendingBookingsCount = query.Where(x => x.BookingStatus.Equals("Onay Bekliyor")).Count();
			return pendingBookingsCount;
		}
        public int GetApprovedBookingsCount() // Toplam Onay bekleyen rezervasyon sayısını döndürüyorum.
		{
			var query = _repo.GetAllQueryable();
            var pendingBookingsCount = query.Where(x => x.BookingStatus.Equals("Onaylandı")).Count();
			return pendingBookingsCount;
		}
        public List<BookingChartDto> GetBookingStats()
        {
            var query = _repo.GetAllQueryable();

            DateTime today = DateTime.Today;
            DateTime fourMonthsAgo = today.AddMonths(-3);

            // 1. SQL tarafında sadece gruplama ve veri çekme
            var rawData = query
                .Where(r => r.BookingDate >= fourMonthsAgo)
                .GroupBy(r => new { r.BookingDate.Year, r.BookingDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Approved = g.Count(x => x.BookingStatus == "Onaylandı"),
                    Pending = g.Count(x => x.BookingStatus == "Onay Bekliyor"),
                    Canceled = g.Count(x => x.BookingStatus == "İptal Edildi")
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToList(); // Burada SQL biter, veriler RAM’e alınır

            // 2. Bellekte DTO'ya mapleme + tarih formatlama
            var result = rawData.Select(x => new BookingChartDto
            {
                Month = new DateTime(x.Year, x.Month, 1).ToString("MMM yyyy"),
                Approved = x.Approved,
                Pending = x.Pending,
                Canceled = x.Canceled
            }).ToList();

            return result;
        }
	}
}
