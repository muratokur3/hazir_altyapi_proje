using Application.Services.AbstractServices;
using Application.Services.ConcreteServices;
using Autofac;
using Infrastructure.Repositorys.AbstractRepositories;
using Infrastructure.Repositorys.ConcreteRepositories;

namespace Application.IoC
{
    public class DependencyResolver : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            builder.RegisterType<ProductRepository>()
                   .As<IProductRepository>()
                   .InstancePerLifetimeScope();

            builder.RegisterType<CategoryRepository>()
                   .As<ICategoryRepository>()
                   .InstancePerLifetimeScope();

            builder.RegisterType<UnitOfWork>()
                   .As<IUnitOfWork>()
                   .InstancePerLifetimeScope();

            builder.RegisterType<ProductService>()
                   .As<IProductService>()
                   .InstancePerLifetimeScope();

            builder.RegisterType<CategoryService>()
                   .As<ICategoryService>()
                   .InstancePerLifetimeScope();
        }
    }
}
