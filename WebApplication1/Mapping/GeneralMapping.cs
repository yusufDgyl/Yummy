using AutoMapper;
using Yummy.WebApi.Dtos.About;
using Yummy.WebApi.Dtos.Booking;
using Yummy.WebApi.Dtos.Category;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Contact;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Image;
using Yummy.WebApi.Dtos.Information;
using Yummy.WebApi.Dtos.Message;
using Yummy.WebApi.Dtos.Notification;
using Yummy.WebApi.Dtos.Product;
using Yummy.WebApi.Dtos.Stat;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Dtos.User;
using Yummy.WebApi.Dtos.YummyEvent;
using Yummy.WebApi.Entities;

namespace Yummy.WebApi.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Feature, AddFeatureDto>().ReverseMap();
            CreateMap<Feature, GetFeatureDto>().ReverseMap();
            CreateMap<Feature, UpdateFeatureDto>().ReverseMap();

            CreateMap<Chef, UpdateChefDto>().ReverseMap();
            CreateMap<Chef, AddChefDto>().ReverseMap();
            CreateMap<Chef, GetChefDto>().ReverseMap();


            // Products tablosundaki Category'nin Foreign key'i sayesinde burada category'nin name'ini çekiyorum. GetProductDto sınıfındaki CategoryName'ine eşitliyorum.
            CreateMap<Product, GetProductDto>().ForMember(x => x.CategoryName , y => y.MapFrom(z => z.Category.Name)).ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Product, AddProductDto>().ReverseMap();

            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, GetCategoryDto>().ReverseMap();

            CreateMap<Information, GetInformationDto>().ReverseMap();
            CreateMap<Information, AddInformationDto>().ReverseMap();
            CreateMap<Information, UpdateInformationDto>().ReverseMap();

            CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, GetTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, AddTestimonialDto>().ReverseMap();

            CreateMap<YummyEvent, AddYummyEventDto>().ReverseMap();
            CreateMap<YummyEvent, GetYummyEventDto>().ReverseMap();
            CreateMap<YummyEvent, UpdateYummyEventDto>().ReverseMap();

            CreateMap<Chef, UpdateChefDto>().ReverseMap();
            CreateMap<Chef, AddChefDto>().ReverseMap();
            CreateMap<Chef, GetChefDto>().ReverseMap();

            CreateMap<Booking, GetBookingDto>().ReverseMap();
            CreateMap<Booking, UpdateBookingDto>().ReverseMap();
            CreateMap<Booking, AddBookingDto>().ReverseMap();

            CreateMap<Message, AddMessageDto>().ReverseMap();
            CreateMap<Message, GetMessageDto>().ReverseMap();
            CreateMap<Message, UpdateMessageDto>().ReverseMap();

            CreateMap<Notification, GetNotificationDto>().ReverseMap();
            CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
            CreateMap<Notification, AddNotificationDto>().ReverseMap();

            CreateMap<About, AddAboutDto>().ReverseMap();
            CreateMap<About, GetAboutDto>().ReverseMap();
            CreateMap<About, UpdateAboutDto>().ReverseMap();

            CreateMap<Image, UpdateImageDto>().ReverseMap();
            CreateMap<Image, AddImageDto>().ReverseMap();
            CreateMap<Image, GetImageDto>().ReverseMap();

            CreateMap<Contact, GetContactDto>().ReverseMap();
            CreateMap<Contact, UpdateContactDto>().ReverseMap();
            CreateMap<Contact, AddContactDto>().ReverseMap();

            CreateMap<User, AddUserDto>().ReverseMap();
            CreateMap<User, GetUserDto>().ReverseMap();
            CreateMap<User, UpdateUserDto>().ReverseMap();

        }
    }
}
