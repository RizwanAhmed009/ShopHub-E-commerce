using ShopHub.Models;
using ShopHub.Repositories.Interfaces;
using ShopHub.Services.Interfaces;

namespace ShopHub.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Category>> GetAllCategories()
            => _repo.GetAllCategories();

        public Task<Category?> GetCategoryById(int id)
            => _repo.GetCategoryById(id);

        public Task<Category> AddCategory(Category category)
            => _repo.AddCategory(category);

        public Task<Category> UpdateCategory(Category category)
            => _repo.UpdateCategory(category);

        public Task<bool> DeleteCategory(int id)
            => _repo.DeleteCategory(id);
    }
}
