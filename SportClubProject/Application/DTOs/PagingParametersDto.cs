namespace SportClubProject.Application.DTOs
{
    public class PagingParametersDto
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        //public string? Search {  get; set; }=string.Empty;
        public string? SearchItem { get; set; }= string.Empty;
        public string? SearchValue { get; set; }= string.Empty;
        public string? SortBy { get; set; }= string.Empty;
        public bool Descending { get; set; }=false;

    }
}
