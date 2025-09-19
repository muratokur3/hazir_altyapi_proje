

namespace Infrastructure.Repositorys.AbstractRepositories;
public interface IUnitOfWork: IAsyncDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }

    Task<int> SaveChangesAsync();
}
