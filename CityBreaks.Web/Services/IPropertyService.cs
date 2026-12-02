using CityBreaks.Web.Models;

namespace CityBreaks.Web.Services
{
    public interface IPropertyService
    {
        Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName);
        Task<bool> DeleteAsync(int id);
    }
}
