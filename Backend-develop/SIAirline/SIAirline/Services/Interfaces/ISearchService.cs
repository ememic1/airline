namespace SIAirline.Services.Interfaces
{
    public interface ISearchService
    {
        Task<IEnumerable<T>> Search<T>(string term, string[] propertiesToSearch) where T : class;
    }
}
