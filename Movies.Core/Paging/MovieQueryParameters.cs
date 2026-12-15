namespace Movies.Core.Paging
{
    public class MovieQueryParameters : PagingParameters
    {
        public string? Genre { get; set; }
        public int? Year { get; set; }
        public string? Actor { get; set; }
    }
}