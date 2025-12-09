using My_Project.DTO_S;

namespace My_Project.Interface;
using System.Threading.Tasks;
using System.Collections.Generic;

    public interface IProductService
    {
        Task<(IEnumerable<ProductDto> Items, int Total)> GetListAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? name);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(ProductCreateDto dto);
        Task<bool> UpdateAsync(int id, ProductCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }

