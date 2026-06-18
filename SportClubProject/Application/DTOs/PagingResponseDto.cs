namespace SportClubProject.Application.DTOs
{
    public class PagingResponseDto<T>
    {
        public List<T>? Data {  get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set;} = 10;        
        public int TotalItems {  get; set; } = 0;

        public int PageCount => Convert.ToInt32(Math.Ceiling((decimal)TotalItems / PageSize));

    }
}
