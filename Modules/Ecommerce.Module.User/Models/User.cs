using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics.Metrics;
using System.Numerics;

namespace Ecommerce.Module.User.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ID { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string BillingAddress { get; set; } = string.Empty;
        [MaxLength(255)]
        public string BillingAddress2 { get; set; } = string.Empty;
        [MaxLength(20)]
        public string? PostalCode { get; set; }

        public int? IdCity { get; set; }
        public City? City { get; set; }

        public int? IdProvince { get; set; }
        public Province? Province { get; set; }

        public int? IdCountry { get; set; }
        public Country? Country { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public int RoleId { get; set; }   // FK
        public Role Role { get; set; } = null!;


    }
}
