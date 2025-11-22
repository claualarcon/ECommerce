using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Module.User.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> entity)
        {
            entity.ToTable("Cities");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(c => c.Province)
                .WithMany(p => p.Cities)
                .HasForeignKey(c => c.ProvinceId)
                .OnDelete(DeleteBehavior.Cascade);
            #region Seed cities
            entity.HasData(
                // Buenos Aires
                new City { Id = 1, Name = "San Miguel", ProvinceId = 1 },
                new City { Id = 2, Name = "La Matanza", ProvinceId = 1 },
                new City { Id = 3, Name = "Capital Federal", ProvinceId = 1 },
                new City { Id = 4, Name = "La Plata", ProvinceId = 1 },
                new City { Id = 5, Name = "Mar del Plata", ProvinceId = 1 },
                // Córdoba
                new City { Id = 6, Name = "Córdoba Capital", ProvinceId = 2 },
                new City { Id = 7, Name = "Villa María", ProvinceId = 2 },
                new City { Id = 8, Name = "Río Cuarto", ProvinceId = 2 },
                // Santa Fe
                new City { Id = 9, Name = "Rosario", ProvinceId = 3 },
                new City { Id = 10, Name = "Santa Fe Capital", ProvinceId = 3 },
                // Mendoza
                new City { Id = 11, Name = "Mendoza Capital", ProvinceId = 4 },
                new City { Id = 12, Name = "San Rafael", ProvinceId = 4 },
                // CDMX
                new City { Id = 13, Name = "Ciudad de México", ProvinceId = 5 },
                new City { Id = 14, Name = "Iztapalapa", ProvinceId = 5 },
                new City { Id = 15, Name = "Gustavo A. Madero", ProvinceId = 5 },
                // Jalisco
                new City { Id = 16, Name = "Guadalajara", ProvinceId = 6 },
                new City { Id = 17, Name = "Zapopan", ProvinceId = 6 },
                new City { Id = 18, Name = "Tlaquepaque", ProvinceId = 6 },
                // Nuevo León
                new City { Id = 19, Name = "Monterrey", ProvinceId = 7 },
                new City { Id = 20, Name = "San Pedro Garza García", ProvinceId = 7 },
                // Puebla
                new City { Id = 21, Name = "Puebla de Zaragoza", ProvinceId = 8 },
                new City { Id = 22, Name = "Cholula", ProvinceId = 8 },
                // Madrid
                new City { Id = 23, Name = "Madrid", ProvinceId = 9 },
                new City { Id = 24, Name = "Móstoles", ProvinceId = 9 },
                new City { Id = 25, Name = "Alcalá de Henares", ProvinceId = 9 },
                // Cataluña
                new City { Id = 26, Name = "Barcelona", ProvinceId = 10 },
                new City { Id = 27, Name = "Badalona", ProvinceId = 10 },
                new City { Id = 28, Name = "Sabadell", ProvinceId = 10 },
                // Andalucía
                new City { Id = 29, Name = "Sevilla", ProvinceId = 11 },
                new City { Id = 30, Name = "Málaga", ProvinceId = 11 },
                new City { Id = 31, Name = "Córdoba", ProvinceId = 11 },
                // Valencia
                new City { Id = 32, Name = "Valencia", ProvinceId = 12 },
                new City { Id = 33, Name = "Alicante", ProvinceId = 12 },
                // Colombia
                new City { Id = 34, Name = "Bogotá", ProvinceId = 13 },
                new City { Id = 35, Name = "Soacha", ProvinceId = 13 },
                new City { Id = 36, Name = "Chía", ProvinceId = 13 },
                new City { Id = 37, Name = "Medellín", ProvinceId = 14 },
                new City { Id = 38, Name = "Bello", ProvinceId = 14 },
                new City { Id = 39, Name = "Itagüí", ProvinceId = 14 },
                new City { Id = 40, Name = "Cali", ProvinceId = 15 },
                new City { Id = 41, Name = "Palmira", ProvinceId = 15 },
                new City { Id = 42, Name = "Barranquilla", ProvinceId = 16 },
                new City { Id = 43, Name = "Soledad", ProvinceId = 16 },
                // Chile
                new City { Id = 44, Name = "Santiago", ProvinceId = 17 },
                new City { Id = 45, Name = "Puente Alto", ProvinceId = 17 },
                new City { Id = 46, Name = "Maipú", ProvinceId = 17 },
                new City { Id = 47, Name = "Valparaíso", ProvinceId = 18 },
                new City { Id = 48, Name = "Viña del Mar", ProvinceId = 18 },
                new City { Id = 49, Name = "Concepción", ProvinceId = 19 },
                new City { Id = 50, Name = "Talcahuano", ProvinceId = 19 },
                new City { Id = 51, Name = "Temuco", ProvinceId = 20 },
                new City { Id = 52, Name = "Villarrica", ProvinceId = 20 }
            );
            #endregion
        }
    }
}
