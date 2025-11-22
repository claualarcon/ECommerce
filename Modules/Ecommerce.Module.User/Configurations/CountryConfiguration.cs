using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Module.User.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Countries");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

            // Seed Countries
            builder.HasData(
                new Country { Id = 1, Name = "Argentina" },
                new Country { Id = 2, Name = "México" },
                new Country { Id = 3, Name = "España" },
                new Country { Id = 4, Name = "Colombia" },
                new Country { Id = 5, Name = "Chile" }
           );
        }
    }
}
