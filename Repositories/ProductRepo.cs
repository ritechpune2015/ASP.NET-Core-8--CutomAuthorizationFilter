using CutomAuthorizationFilter.Models;
using Microsoft.EntityFrameworkCore;

namespace CutomAuthorizationFilter.Repositories
{
    public class ProductRepo : IProduct
    {
        CompanyContext cc;
        public ProductRepo(CompanyContext cc)
        {
            this.cc = cc;
        }
        public async Task<List<Product>> GetProducts()
        {
            return await cc.Products.ToListAsync();
        }
    }
}
