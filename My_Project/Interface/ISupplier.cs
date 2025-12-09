using My_Project.DTO_S;

namespace My_Project.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;
public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllAsync();
        Task<SupplierDto?> GetByIdAsync(int id);
        Task<SupplierDto> CreateAsync(SupplierCreateDto dto);
        Task<bool> UpdateAsync(int id, SupplierCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }

