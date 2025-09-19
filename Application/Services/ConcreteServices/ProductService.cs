using Application.Models.DTOs.Product;
using Application.Models.VMs.Product;
using Application.Services.AbstractServices;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Repositorys.AbstractRepositories;

namespace Application.Services.ConcreteServices;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IMapper mapper,IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<ProductVm>> GetAllProductsAsync()
    {
        var products = await _unitOfWork.Products.GetAllProductsWithCategoriesAsync();
        return _mapper.Map<List<ProductVm>>(products);
    }
    public async Task<ProductVm> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoriesAsync(id);
        if (product == null) return null;

        return _mapper.Map<ProductVm>(product);
    }
    public async Task<ProductVm> CreateProductAsync(CreateProductDto createProductDto)
    {

        var newProduct = _mapper.Map<Product>(createProductDto);

        newProduct.ProductCategories = createProductDto.CategoryIds
            .Select(id => new ProductCategory { CategoryId = id }).ToList();

        await _unitOfWork.Products.AddAsync(newProduct);
        await _unitOfWork.SaveChangesAsync();

        var productWithCategories = await _unitOfWork.Products.GetByIdWithCategoriesAsync(newProduct.Id);

        var productVm = _mapper.Map<ProductVm>(productWithCategories);
        return productVm;
    }
    public async Task<ProductVm> UpdateProductAsync(UpdateProductDto updateDto)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoriesAsync(updateDto.Id);
        if (product == null)
            throw new Exception("Product not found.");

        _mapper.Map(updateDto, product); 

        product.ProductCategories.Clear();

        product.ProductCategories = updateDto.CategoryIds
            .Select(id => new ProductCategory { CategoryId = id }).ToList();

        await _unitOfWork.SaveChangesAsync();

        var updatedProduct = await _unitOfWork.Products.GetByIdWithCategoriesAsync(product.Id);
        return _mapper.Map<ProductVm>(updatedProduct);
    }
    public async Task DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoriesAsync(id);
        if (product == null)
            throw new Exception("Product not found.");

        product.ProductCategories.Clear();

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();
    }

}
