namespace Yummy.WebApi.PagingFilteringSorting
{
	public class Result<T>
	{
		public IEnumerable<T> Data { get; set; }
		public int Page { get; set; }
		public int PageSize { get; set; }
		public int TotalCount { get; set; }
		public string? Sort { get; set; }
		public string? Search { get; set; }

		public Result(IEnumerable<T> _items, int _page, int _pageSize, int _totalCount, string? sort , string? search)
		{
			Data = _items;
			Page = _page;
			PageSize = _pageSize;
			TotalCount = _totalCount;
			Sort = sort;
			Search = search;
		}
	}
}
