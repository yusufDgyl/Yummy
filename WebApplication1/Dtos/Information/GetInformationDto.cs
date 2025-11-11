namespace Yummy.WebApi.Dtos.Information
{
    public class GetInformationDto
    {
        public int InformationId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
    }
}
