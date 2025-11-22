using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Module.User.Configurations
{
    public class ProvinceConfiguration : IEntityTypeConfiguration<Province>
    {
        public void Configure(EntityTypeBuilder<Province> entity)
        {
            entity.ToTable("Provinces");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(p => p.Country)
                .WithMany(c => c.Provinces)
                .HasForeignKey(p => p.CountryId)
                .OnDelete(DeleteBehavior.Cascade);

            #region Seed Provinces
            entity.HasData(
                // Argentina
                new Province { Id = 1, Name = "Buenos Aires", CountryId = 1 },
                new Province { Id = 2, Name = "Córdoba", CountryId = 1 },
                new Province { Id = 3, Name = "Santa Fe", CountryId = 1 },
                new Province { Id = 4, Name = "Mendoza", CountryId = 1 },
                // México
                new Province { Id = 5, Name = "Ciudad de México", CountryId = 2 },
                new Province { Id = 6, Name = "Jalisco", CountryId = 2 },
                new Province { Id = 7, Name = "Nuevo León", CountryId = 2 },
                new Province { Id = 8, Name = "Puebla", CountryId = 2 },
                // España
                new Province { Id = 9, Name = "Madrid", CountryId = 3 },
                new Province { Id = 10, Name = "Cataluña", CountryId = 3 },
                new Province { Id = 11, Name = "Andalucía", CountryId = 3 },
                new Province { Id = 12, Name = "Valencia", CountryId = 3 },
                // Colombia
                new Province { Id = 13, Name = "Cundinamarca", CountryId = 4 },
                new Province { Id = 14, Name = "Antioquia", CountryId = 4 },
                new Province { Id = 15, Name = "Valle del Cauca", CountryId = 4 },
                new Province { Id = 16, Name = "Atlántico", CountryId = 4 },
                // Chile
                new Province { Id = 17, Name = "Región Metropolitana", CountryId = 5 },
                new Province { Id = 18, Name = "Valparaíso", CountryId = 5 },
                new Province { Id = 19, Name = "Biobío", CountryId = 5 },
                new Province { Id = 20, Name = "Araucanía", CountryId = 5 }
            );
            #endregion
        }
    }
}
