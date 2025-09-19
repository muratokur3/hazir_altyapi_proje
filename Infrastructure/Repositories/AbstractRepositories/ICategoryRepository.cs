

using Domain.Entities;

namespace Infrastructure.Repositorys.AbstractRepositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<List<Category>> GetAllWithSubCategoriesAsync();
    Task<Category> GetByIdWithSubCategoriesAsync(int id);

}
