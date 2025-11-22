using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Ecommerce.Module.User.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Module.User.Services
{
    public class ProvinceService : IProvinceService
    {
        private readonly UserDbContext _context;

        public ProvinceService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProvinceDto>> GetAllAsync()
        {
            try
            {
                List<Province> lstProvince = await _context.Provinces.ToListAsync() ?? throw new Exception("Province not found");
                List<ProvinceDto> lstProvinceDto = new List<ProvinceDto>();

                foreach (var item in lstProvince)
                {
                    lstProvinceDto.Add(new ProvinceDto
                    {
                        Id = item.Id,
                        Name = item.Name
                    });
                }

                return lstProvinceDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ProvinceDto> GetById(int id)
        {
            try
            {
                Province? Province = await _context.Provinces.FirstOrDefaultAsync(x => x.Id == id);
                ProvinceDto? ProvinceDto = Province != null ? (new ProvinceDto
                {
                    Id = Province.Id,
                    Name = Province.Name
                }) : null;

                return ProvinceDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ProvinceDto>> GetAllByCountry(int id)
        {
            try
            {
                List<Province> lstProvince = await _context.Provinces.Where(x => x.CountryId == id).ToListAsync();
                List<ProvinceDto> lstProvinceDto = new List<ProvinceDto>();

                if (lstProvince == null) return lstProvinceDto;

                foreach (var item in lstProvince)
                {
                    lstProvinceDto.Add(new ProvinceDto
                    {
                        Id = item.Id,
                        Name = item.Name
                    });
                }

                return lstProvinceDto;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
