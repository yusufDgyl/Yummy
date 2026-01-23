using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.PagingFilteringSorting;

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
        public int GetApprovedBookingsCount() // Toplam Onaylanan rezervasyon sayısını döndürüyorum.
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

		public Result<Booking> FilteredSortedItems(int page, int pageSize, string? sort, string? search)
		{
            var query = _repo.GetAllQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.NameSurname.Contains(search));
            }

            query = ApplySorting(query,sort);

            var totalCount = query.Count();

            var items = query.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToList();

            return new Result<Booking>(items,page,pageSize,totalCount,sort,search);
		}
        private IQueryable<Booking> ApplySorting(IQueryable<Booking> query, string? sort)
        {
            if (string.IsNullOrEmpty(sort))
            {
                return query.OrderBy(p => p.BookingDate);
            }

			TextInfo textInfo = new CultureInfo("en-Us", false).TextInfo;
			sort = textInfo.ToTitleCase(sort);

			bool descending = sort.StartsWith("-"); // sort'un başınsa - var mı yok mu kontrol ediyorum
			string property = descending ? sort.Substring(1) : sort; // eğerki - varsa -'yi alıp property'e atıyoruz yoksa zaten direkt atıyoruz.


			return descending
				? query.OrderByDescending(p => EF.Property<object>(p, property)) // eğerki başında - varsa yani azalarak gidecek
				: query.OrderBy(p => EF.Property<object>(p, property)); // eğerki başında - yoksa yani artarak gidecek
		}

        public string ChangeStatus(int id, ChangeBookingStatusDto dto)
        {
            var booking = _repo.GetById(id);
            if (booking == null)
            {
                return "Geçerli rezervasyon bulunamadı!";
            }
            booking.BookingStatus = dto.BookingStatus;
            _repo.Update(booking);
            return "Durum Güncellendi";

        }
    }
}
