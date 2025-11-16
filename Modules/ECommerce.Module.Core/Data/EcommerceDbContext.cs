using Microsoft.EntityFrameworkCore;

namespace ECommerce.Module.Core.Data
{
    public class EcommerceDbContext : DbContext
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
        {
        }
        

    }
}
