using Application.Models.DTOs.Category;
using Application.Models.VMs.Category;
using Application.Services.AbstractServices;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Repositorys.AbstractRepositories;

namespace Application.Services.ConcreteServices;
public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CategoryVm> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        var category = _mapper.Map<Category>(createCategoryDto);
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Categories.GetByIdWithSubCategoriesAsync(category.Id);
        return _mapper.Map<CategoryVm>(created);
    }

    public async Task<List<CategoryVm>> GetAllCategoriesAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllWithSubCategoriesAsync();
        return _mapper.Map<List<CategoryVm>>(categories);
    }
    public async Task<CategoryVm> UpdateCategoryAsync(UpdateCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdWithSubCategoriesAsync(dto.Id);
        if (category == null)
            throw new Exception("Category not found.");

        _mapper.Map(dto, category);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CategoryVm>(category);
    }
    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdWithSubCategoriesAsync(id);
        if (category == null)
            throw new Exception("Category not found.");

        if (category.SubCategories.Any())
            throw new Exception("This category has subcategories, delete them first.");

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync();
    }

}

