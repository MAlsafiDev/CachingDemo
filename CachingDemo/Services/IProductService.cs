using CachingDemo.Models;

namespace CachingDemo.Services
{
    public interface IProductService
    {
        Task<Product?> GetByIdAsync(int id);

        Task<List<Product>> GetAllAsync();

        Task UpdateAsync(Product product);
    }
}
