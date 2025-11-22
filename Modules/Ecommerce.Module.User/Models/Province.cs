namespace Ecommerce.Module.User.Models
{
    public class Province
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public Country Country { get; set; } = null!;
        public List<City> Cities { get; set; } = new();
    }
}
