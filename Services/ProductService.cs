using ShopHub.Models;
using ShopHub.Repositories.Interfaces;
using ShopHub.Services.Interfaces;

namespace ShopHub.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Product>> GetAllProducts()
            => _repo.GetAllProducts();

        public Task<Product?> GetProductById(int id)
            => _repo.GetProductById(id);

        public Task<Product> AddProduct(Product product)
            => _repo.AddProduct(product);

        public Task<Product> UpdateProduct(Product product)
            => _repo.UpdateProduct(product);

        public Task<bool> DeleteProduct(int id)
            => _repo.DeleteProduct(id);
    }
}
