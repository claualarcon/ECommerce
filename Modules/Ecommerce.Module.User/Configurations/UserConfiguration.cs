using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Module.User.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<Models.User>
    {
        public void Configure(EntityTypeBuilder<Models.User> entity)
        {
            entity.ToTable("Users");

            entity.HasKey(u => u.ID);

            entity.Property(u => u.ID)
                .ValueGeneratedOnAdd();

            entity.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.CreateAt)
                .IsRequired();

            entity.Property(u => u.RoleId)
                .IsRequired();

            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Country)
                .WithMany()
                .HasForeignKey(u => u.IdCountry)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(u => u.Province)
                .WithMany()
                .HasForeignKey(u => u.IdProvince)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(u => u.City)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.IdCity)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
