namespace Yummy.WebApi.Dtos.Information
{
    public class UpdateInformationDto
    {
        public int ServiceId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
    }
}
