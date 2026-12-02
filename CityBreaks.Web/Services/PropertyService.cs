using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly CityBreaksContext _context;

        public PropertyService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName)
        {
            IQueryable<Property> query = _context.Properties
                .AsNoTracking()
                .Where(property => property.DeletedAt == null)
                .Include(property => property.City)
                .ThenInclude(city => city.Country);

            if (minPrice.HasValue)
            {
                query = query.Where(property => property.PricePerNight >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(property => property.PricePerNight <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(cityName))
            {
                var normalizedCityName = cityName.Trim();
                query = query.Where(property => EF.Functions.Collate(property.City.Name, "NOCASE") == normalizedCityName);
            }

            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                var normalizedPropertyName = propertyName.Trim().ToLower();
                query = query.Where(property => property.Name.ToLower().Contains(normalizedPropertyName));
            }

            return await query.OrderBy(property => property.City.Name)
                .ThenBy(property => property.Name)
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property is null || property.DeletedAt.HasValue)
            {
                return false;
            }

            property.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
