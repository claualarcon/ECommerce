using Ecommerce.Module.User.Enums;
using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Module.User.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options)
            : base(options)
        {
        }

        public DbSet<Models.User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<Models.User>(entity =>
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
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId);
            });



            modelBuilder.Entity<Role>(entity =>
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
            });
        }
    }
}
