using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using try3.Data;
using try3.Models;

namespace try3.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository()
        {
            _context = new AppDbContext();
        }

        public async Task<ObservableCollection<Product>>
            GetAllProductsAsync()
        {
            var products =
                await _context.Products.ToListAsync();

            return new ObservableCollection<Product>(
                products);
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Product product)
        {
            _context.Products.Remove(product);

            await _context.SaveChangesAsync();
        }
    }
}