using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Module.User.Interfaces;

namespace Ecommerce.Module.User.Services
{
    public class CountryService : ICountryService
    {
        private readonly UserDbContext _context;

        public CountryService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<List<CountryDto>> GetAllAsync()
        {
            try
            {
                List<Country> lstCountry = await _context.Countries.ToListAsync() ?? throw new Exception("User not found");
                List<CountryDto> lstCountryDto = new List<CountryDto>();

                foreach (var item in lstCountry)
                {
                    lstCountryDto.Add(new CountryDto
                    {
                        ID = item.Id,
                        Name = item.Name
                    });
                }

                return lstCountryDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CountryDto> GetById(int id)
        {
            try
            {
                Country? Country = await _context.Countries.FirstOrDefaultAsync(x => x.Id == id);
                CountryDto? CountryDto =
                    Country != null ?
                    (new CountryDto
                    {
                        ID = Country.Id,
                        Name = Country.Name
                    }) : null;

                return CountryDto;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
