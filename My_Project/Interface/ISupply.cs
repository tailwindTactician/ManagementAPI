using My_Project.DTO_S;
namespace My_Project.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

    public interface ISupplyService
    {
        Task<IEnumerable<SupplyDto>> GetAllAsync();
        Task<SupplyDto?> GetByIdAsync(int id);
        Task<SupplyDto> CreateAsync(SupplyCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }

