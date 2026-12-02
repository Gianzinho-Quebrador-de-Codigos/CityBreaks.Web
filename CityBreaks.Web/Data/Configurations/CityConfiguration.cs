using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.Property(city => city.Id)
                .HasColumnName("id");

            builder.Property(city => city.Name)
                .HasColumnName("city_name");

            builder.Property(city => city.CountryId)
                .HasColumnName("country_id");

            builder.HasData(
                new { Id = 1, Name = "Cuiabá", CountryId = 1 },
                new { Id = 2, Name = "São Paulo", CountryId = 1 },
                new { Id = 3, Name = "Lisboa", CountryId = 2 },
                new { Id = 4, Name = "Porto", CountryId = 2 },
                new { Id = 5, Name = "Paris", CountryId = 3 });
        }
    }
}
