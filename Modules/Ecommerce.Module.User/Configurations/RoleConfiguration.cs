using Ecommerce.Module.User.Enums;
using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Module.User.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> entity)
        {
            entity.ToTable("Roles");
            entity.HasKey(r => r.ID);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasData(
                new Role { ID = (int)UserRoleEnum.Admin, Name = UserRoleEnum.Admin.ToString() },
                new Role { ID = (int)UserRoleEnum.Vendor, Name = UserRoleEnum.Vendor.ToString() },
                new Role { ID = (int)UserRoleEnum.User, Name = UserRoleEnum.User.ToString() }
            );
        }
    }
}
