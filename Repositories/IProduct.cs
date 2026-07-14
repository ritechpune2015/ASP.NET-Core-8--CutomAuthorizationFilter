using CutomAuthorizationFilter.Models;

namespace CutomAuthorizationFilter.Repositories
{
    public interface IProduct
    {
        Task<List<Product>> GetProducts();
    }
}
