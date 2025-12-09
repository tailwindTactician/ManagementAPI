using Microsoft.EntityFrameworkCore;
using AutoMapper;
using My_Project.Data;
using My_Project.DTO_S;
using My_Project.Entiti_s;
using My_Project.Interface;

namespace Inventory.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ProductService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<(IEnumerable<ProductDto> Items, int Total)> GetListAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? name)
        {
            var query = _db.Products.AsQueryable();
            if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
            if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(name)) query = query.Where(p => p.Name.Contains(name));
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items.Select(p => _mapper.Map<ProductDto>(p)), total);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var ent = await _db.Products.FindAsync(id);
            return ent == null ? null : _mapper.Map<ProductDto>(ent);
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
        {
            var ent = _mapper.Map<Product>(dto);
            _db.Products.Add(ent);
            await _db.SaveChangesAsync();
            return _mapper.Map<ProductDto>(ent);
        }

        public async Task<bool> UpdateAsync(int id, ProductCreateDto dto)
        {
            var ent = await _db.Products.FindAsync(id);
            if (ent == null) return false;
            _mapper.Map(dto, ent);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ent = await _db.Products.FindAsync(id);
            if (ent == null) return false;
            _db.Products.Remove(ent);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
