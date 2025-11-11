namespace Yummy.WebApi.Dtos.About
{
	public class UpdateAboutDto
	{
		public int AboutId { get; set; }
		public string Title { get; set; }
		public string ImageUrl { get; set; }
		public string VideoCoverImageUrl { get; set; }
		public string VideoUrl { get; set; }
		public string Description { get; set; }
		public string Phone { get; set; }
	}
}
