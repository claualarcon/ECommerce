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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<Models.User>();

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
        }
    }
}
