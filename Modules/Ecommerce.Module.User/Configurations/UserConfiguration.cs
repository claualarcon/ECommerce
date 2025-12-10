using Ecommerce.Module.User.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography;
using System.Text;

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

            #region Seed Users
            // Hash fijo para contraseña "123456" usando salt fijo para seed
            string seedPasswordHash = GenerateSeedPasswordHash("123456");
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            entity.HasData(
                // Usuario Admin
                new Models.User
                {
                    ID = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Admin",
                    LastName = "Sistema",
                    Email = "admin@example.com",
                    PasswordHash = seedPasswordHash,
                    PhoneNumber = "+54 11 1234-5678",
                    BillingAddress = "Av. Corrientes 1234",
                    BillingAddress2 = "Piso 5, Departamento A",
                    PostalCode = "C1043AAX",
                    IdCountry = 1,
                    IdProvince = 1,
                    IdCity = 2,
                    CreateAt = seedDate,
                    RoleId = (int)UserRoleEnum.Admin
                },
                // Usuario Vendor
                new Models.User
                {
                    ID = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Vendor",
                    LastName = "Comercio",
                    Email = "vendor@example.com",
                    PasswordHash = seedPasswordHash,
                    PhoneNumber = "+54 11 1234-5678",
                    BillingAddress = "Av. Corrientes 1234",
                    BillingAddress2 = "Piso 5, Departamento A",
                    PostalCode = "C1043AAX",
                    IdCountry = 1,
                    IdProvince = 1,
                    IdCity = 2,
                    CreateAt = seedDate,
                    RoleId = (int)UserRoleEnum.Vendor
                },
                // Usuario User (Cacho Pérez)
                new Models.User
                {
                    ID = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "cacho",
                    LastName = "Pérez",
                    Email = "cacho.perez@example.com",
                    PasswordHash = seedPasswordHash,
                    PhoneNumber = "+54 11 1234-5678",
                    BillingAddress = "Av. Corrientes 1234",
                    BillingAddress2 = "Piso 5, Departamento A",
                    PostalCode = "C1043AAX",
                    IdCountry = 1,
                    IdProvince = 1,
                    IdCity = 2,
                    CreateAt = seedDate,
                    RoleId = (int)UserRoleEnum.User
                }
            );
            #endregion
        }

        private static string GenerateSeedPasswordHash(string password)
        {
            // Salt fijo para seed (16 bytes)
            byte[] salt = Convert.FromBase64String("AAAAAAAAAAAAAAAAAAAAAA==");
            string saltBase64 = Convert.ToBase64String(salt);

            // Convertir a bytes el password + salt
            byte[] combinedBytes = Encoding.UTF8.GetBytes(password + saltBase64);

            // Generar hash SHA256
            using var sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(combinedBytes);
            string hashBase64 = Convert.ToBase64String(hashBytes);

            // Guardar formato: "salt:hash"
            return $"{saltBase64}:{hashBase64}";
        }
    }
}
