using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Module.User.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        public DbSet<Models.User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Models.User>(entity =>
            {
                entity.HasKey(u => u.ID);

                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.HasIndex(u => u.Password)
                    .IsUnique();

                entity.Property(u => u.CreateAt)
                    .IsRequired();
            });
        }
    }
}
