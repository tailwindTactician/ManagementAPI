using Microsoft.EntityFrameworkCore;
using AutoMapper;
using My_Project.Data;
using My_Project.DTO_S;
using My_Project.Entiti_s;
using My_Project.Interface;

namespace Inventory.Services
{
    public class SupplyService : ISupplyService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SupplyService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplyDto>> GetAllAsync()
        {
            var list = await _db.Supplies.Include(s => s.SupplyProducts).ToListAsync();
            return list.Select(s => _mapper.Map<SupplyDto>(s));
        }

        public async Task<SupplyDto?> GetByIdAsync(int id)
        {
            var ent = await _db.Supplies.Include(s => s.SupplyProducts).FirstOrDefaultAsync(s => s.Id == id);
            return ent == null ? null : _mapper.Map<SupplyDto>(ent);
        }

        public async Task<SupplyDto> CreateAsync(SupplyCreateDto dto)
        {
            var supplier = await _db.Suppliers.FindAsync(dto.SupplierId);
            if (supplier == null) throw new KeyNotFoundException("Supplier not found");

            var supply = new Supply
            {
                SupplierId = dto.SupplierId,
                Date = dto.Date
            };

            _db.Supplies.Add(supply);
            await _db.SaveChangesAsync();

            foreach (var item in dto.Items)
            {
                var product = await _db.Products.FindAsync(item.ProductId);
                if (product == null) continue;
                var sp = new SupplyProduct
                {
                    SupplyId = supply.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                };
                _db.SupplyProducts.Add(sp);
                product.Quantity += item.Quantity;
            }

            await _db.SaveChangesAsync();

            var created = await _db.Supplies.Include(s => s.SupplyProducts).FirstOrDefaultAsync(s => s.Id == supply.Id);
            return _mapper.Map<SupplyDto>(created!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ent = await _db.Supplies.Include(s => s.SupplyProducts).FirstOrDefaultAsync(s => s.Id == id);
            if (ent == null) return false;
            foreach (var sp in ent.SupplyProducts)
            {
                var product = await _db.Products.FindAsync(sp.ProductId);
                if (product != null) product.Quantity -= sp.Quantity;
            }
            _db.SupplyProducts.RemoveRange(ent.SupplyProducts);
            _db.Supplies.Remove(ent);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
