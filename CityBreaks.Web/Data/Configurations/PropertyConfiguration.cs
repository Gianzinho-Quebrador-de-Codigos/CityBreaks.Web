using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.Property(property => property.Id)
                .HasColumnName("id");

            builder.Property(property => property.Name)
                .HasColumnName("property_name")
                .HasMaxLength(200);

            builder.Property(property => property.PricePerNight)
                .HasColumnName("price_per_night");

            builder.Property(property => property.CityId)
                .HasColumnName("city_id");

            builder.Property(property => property.DeletedAt)
                .HasColumnName("deleted_at");

            builder.HasQueryFilter(property => property.DeletedAt == null);

            builder.HasData(
                new { Id = 1, Name = "Pousada Jardim Cuiabano", PricePerNight = 280m, CityId = 1 },
                new { Id = 2, Name = "Apartamento Centro de Cuiabá", PricePerNight = 420m, CityId = 1 },
                new { Id = 3, Name = "Studio Avenida Paulista", PricePerNight = 350m, CityId = 2 },
                new { Id = 4, Name = "Apartamento Jardins", PricePerNight = 620m, CityId = 2 },
                new { Id = 5, Name = "Apartamento Alfama", PricePerNight = 390m, CityId = 3 },
                new { Id = 6, Name = "Casa Jardim de Lisboa", PricePerNight = 680m, CityId = 3 },
                new { Id = 7, Name = "Studio Ribeira", PricePerNight = 310m, CityId = 4 },
                new { Id = 8, Name = "Casa Jardim do Porto", PricePerNight = 470m, CityId = 4 },
                new { Id = 9, Name = "Apartamento Montmartre", PricePerNight = 750m, CityId = 5 },
                new { Id = 10, Name = "Studio Quartier Latin", PricePerNight = 980m, CityId = 5 });
        }
    }
}
