using Microsoft.EntityFrameworkCore;
using Yummy.WebApi.Entities;

namespace Yummy.WebApi.Context
{
    public class AppDbContext : DbContext
    {       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=YUSUFLAPTOP\\SQLEXPRESS;Database=ApiYummyDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        DbSet<Booking> Bookings { get; set; }
        DbSet<Category> Categories{ get; set; }
        DbSet<Chef> Chefs{ get; set; }
        DbSet<Contact> Contacts{ get; set; }
        DbSet<Feature> Features{ get; set; }
        DbSet<Image> Images{ get; set; }
        DbSet<Message> Messages{ get; set; }
        DbSet<Product> Products{ get; set; }
        DbSet<Information> Informations{ get; set; }
        DbSet<Testimonial> Testimonials{ get; set; }
        DbSet<YummyEvent> YummyEvents{ get; set; }
        DbSet<Notification> Notifications{ get; set; }
        DbSet<About> Abouts{ get; set; }
        DbSet<User> Users{ get; set; }

    }
}
