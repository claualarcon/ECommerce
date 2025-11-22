using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface ICityService
    {
        Task<List<CityDto>> GetAllAsync();
        Task<CityDto> GetById(int id);
        Task<List<CityDto>> GetAllByProvince(int id);
    }
}
