using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface ICountryService
    {
        Task<List<CountryDto>> GetAllAsync();
        Task<CountryDto> GetById(int id);
    }
}
