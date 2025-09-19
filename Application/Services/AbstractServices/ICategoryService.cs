using Application.Models.DTOs.Category;
using Application.Models.VMs.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.AbstractServices
{
   public interface ICategoryService
    {
        Task<List<CategoryVm>> GetAllCategoriesAsync();
        Task<CategoryVm> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
        Task<CategoryVm> UpdateCategoryAsync(UpdateCategoryDto dto);
        Task DeleteCategoryAsync(int id);

    }
}
