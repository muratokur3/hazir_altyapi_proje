using Domain.Entities;
namespace Infrastructure.Repositorys.AbstractRepositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetAllProductsWithCategoriesAsync();
    Task<Product> GetByIdWithCategoriesAsync(int id);

}
