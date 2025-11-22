using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Module.User.Services
{
    public class CityService : ICityService
    {
        private readonly UserDbContext _context;
        private List<CityDto> lstCitiesDto = [];

        public CityService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<List<CityDto>> GetAllAsync()
        {
            try
            {
                List<City> lstCities = await _context.Cities.ToListAsync() ?? throw new Exception("City not found");

                foreach (var item in lstCities)
                {
                    lstCitiesDto.Add(new CityDto
                    {
                        Id = item.Id,
                        Name = item.Name
                    });
                }

                return lstCitiesDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CityDto> GetById(int id)
        {
            try
            {
                City? city = await _context.Cities.FirstOrDefaultAsync(x => x.Id == id);

                CityDto? cityDto = city != null ? new()
                {
                    Id = city.Id,
                    Name = city.Name
                } : null ;

                return cityDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CityDto>> GetAllByProvince(int id)
        {
            try
            {
                List<City> lstCities = await _context.Cities.Where(x => x.ProvinceId == id).ToListAsync() ?? throw new Exception("Cities by province not found");

                foreach (var item in lstCities)
                {
                    lstCitiesDto.Add(new CityDto
                    {
                        Id = item.Id,
                        Name = item.Name
                    });
                }

                return lstCitiesDto;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
