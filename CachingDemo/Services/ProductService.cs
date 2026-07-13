using CachingDemo.Models;
using CachingDemo.Repositories;
using CachingDemo.Services.Cache;

namespace CachingDemo.Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cacheService;

        public ProductService(IProductRepository repository, ICacheService cacheService)
        {
            _repository = repository;
            _cacheService = cacheService;
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            var key = $"Product:{id}";

            Console.WriteLine("Checking Cache...");

            if (_cacheService.TryGetValue<Product>(key, out var product))
            {
                Console.WriteLine("Cache Hit ✅");

                return product;
            }

            Console.WriteLine("Cache Miss ❌");

            product = await _repository.GetByIdAsync(id);

            if (product is null)
                return null;

            _cacheService.Set(key, product, TimeSpan.FromSeconds(30));

            Console.WriteLine("Saved To Cache");

            return product;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            await _repository.UpdateAsync(product);

            _cacheService.Remove($"Product:{product.Id}");

            Console.WriteLine("Cache Removed");
        }
    }
}
