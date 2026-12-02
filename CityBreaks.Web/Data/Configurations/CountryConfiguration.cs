using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(country => country.Id)
                .HasColumnName("id");

            builder.Property(country => country.CountryCode)
                .HasColumnName("country_code");

            builder.Property(country => country.CountryName)
                .HasColumnName("country_name")
                .HasMaxLength(100);

            builder.HasData(
                new { Id = 1, CountryCode = "BR", CountryName = "Brasil" },
                new { Id = 2, CountryCode = "PT", CountryName = "Portugal" },
                new { Id = 3, CountryCode = "FR", CountryName = "França" });
        }
    }
}
