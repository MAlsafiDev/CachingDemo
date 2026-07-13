using CachingDemo.Models;
using System.Diagnostics;

namespace CachingDemo.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static readonly List<Product> Products =
        [
            new()
        {
            Id = 1,
            Name = "Laptop",
            Price = 50000,
            Description = "Gaming Laptop"
        },
        new()
        {
            Id = 2,
            Name = "iPhone",
            Price = 60000,
            Description = "Apple Phone"
        },
        new()
        {
            Id = 3,
            Name = "Mouse",
            Price = 700,
            Description = "Wireless Mouse"
        }
        ];

        public async Task<Product?> GetByIdAsync(int id)
        {
            Console.WriteLine("Database Called...");

            var watch = Stopwatch.StartNew();

            await Task.Delay(3000);

            watch.Stop();

            Console.WriteLine($"Database Time = {watch.ElapsedMilliseconds} ms");

            return Products.FirstOrDefault(x => x.Id == id);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            Console.WriteLine("Database Called...");

            var watch = Stopwatch.StartNew();

            await Task.Delay(3000);

            watch.Stop();

            Console.WriteLine($"Database Time = {watch.ElapsedMilliseconds} ms");

            return Products;
        }

        public async Task UpdateAsync(Product product)
        {
            await Task.Delay(500);

            var old = Products.First(x => x.Id == product.Id);

            old.Name = product.Name;
            old.Price = product.Price;
            old.Description = product.Description;
        }
    }
}
