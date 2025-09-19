using Application.Models.DTOs.Product;
using Application.Models.VMs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.AbstractServices
{
   public interface IProductService
    {
        Task<List<ProductVm>> GetAllProductsAsync();
        Task<ProductVm> GetProductByIdAsync(int id);
        Task<ProductVm> CreateProductAsync(CreateProductDto createProductDto);
        Task<ProductVm> UpdateProductAsync(UpdateProductDto updateDto);
        Task DeleteProductAsync(int id);

    }
}
