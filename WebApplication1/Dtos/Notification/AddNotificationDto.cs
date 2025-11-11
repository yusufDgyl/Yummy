namespace Yummy.WebApi.Dtos.Notification
{
    public class AddNotificationDto
    {
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}
