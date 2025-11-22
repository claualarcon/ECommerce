using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface IProvinceService
    {
        Task<List<ProvinceDto>> GetAllAsync();
        Task<ProvinceDto> GetById(int id);
        Task<List<ProvinceDto>> GetAllByCountry(int id);
    }
}
