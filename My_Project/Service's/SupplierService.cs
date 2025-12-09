using Microsoft.EntityFrameworkCore;
using AutoMapper;
using My_Project.Data;
using My_Project.DTO_S;
using My_Project.Entiti_s;
using My_Project.Interface;

namespace Inventory.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SupplierService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplierDto>> GetAllAsync()
        {
            var list = await _db.Suppliers.ToListAsync();
            return list.Select(s => _mapper.Map<SupplierDto>(s));
        }

        public async Task<SupplierDto?> GetByIdAsync(int id)
        {
            var ent = await _db.Suppliers.FindAsync(id);
            return ent == null ? null : _mapper.Map<SupplierDto>(ent);
        }

        public async Task<SupplierDto> CreateAsync(SupplierCreateDto dto)
        {
            var ent = _mapper.Map<Supplier>(dto);
            _db.Suppliers.Add(ent);
            await _db.SaveChangesAsync();
            return _mapper.Map<SupplierDto>(ent);
        }

        public async Task<bool> UpdateAsync(int id, SupplierCreateDto dto)
        {
            var ent = await _db.Suppliers.FindAsync(id);
            if (ent == null) return false;
            _mapper.Map(dto, ent);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ent = await _db.Suppliers.FindAsync(id);
            if (ent == null) return false;
            _db.Suppliers.Remove(ent);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}