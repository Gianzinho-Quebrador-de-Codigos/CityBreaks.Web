using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class CityService : ICityService
    {
        private readonly CityBreaksContext _context;

        public CityService(CityBreaksContext context)
        {
            _context = context;
        }

        public Task<List<City>> GetAllAsync()
        {
            return _context.Cities
                .AsNoTracking()
                .Include(city => city.Country)
                .Include(city => city.Properties.OrderBy(property => property.Name))
                .OrderBy(city => city.Name)
                .ToListAsync();
        }

        public Task<City?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Task.FromResult<City?>(null);
            }

            var cityName = name.Trim();

            return _context.Cities
                .AsNoTracking()
                .Include(city => city.Country)
                .Include(city => city.Properties.OrderBy(property => property.Name))
                .FirstOrDefaultAsync(city => EF.Functions.Collate(city.Name, "NOCASE") == cityName);
        }
    }
}
