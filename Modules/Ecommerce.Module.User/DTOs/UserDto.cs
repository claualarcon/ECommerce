using Ecommerce.Module.User.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Module.User.DTOs
{
    public class UserDto
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public string BillingAddress2 { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public RoleDto Role { get; set; }
        public CityDto? CityDto { get; set; }
        public ProvinceDto? ProvinceDto { get; set; }
        public CountryDto? CountryDto { get; set; }
    }
}
