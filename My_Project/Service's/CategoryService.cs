using AutoMapper;
using My_Project.Data;
using My_Project.DTO_S;
using My_Project.Entiti_s;
using My_Project.Interface;
namespace My_Project.Service_s;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;


    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CategoryService( ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var list = await _db.Categories.ToListAsync();
            return list.Select(c => _mapper.Map<CategoryDto>(c));
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var ent = await _db.Categories.FindAsync(id);
            return ent == null ? null : _mapper.Map<CategoryDto>(ent);
        }

        public async Task<CategoryDto> CreateAsync(CategoryCreateDto dto)
        {
            var ent = _mapper.Map<Category>(dto);
            _db.Categories.Add(ent);
            await _db.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(ent);
        }

        public async Task<bool> UpdateAsync(int id, CategoryCreateDto dto)
        {
            var ent = await _db.Categories.FindAsync(id);
            if (ent == null) return false;
            _mapper.Map(dto, ent);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ent = await _db.Categories.FindAsync(id);
            if (ent == null) return false;
            _db.Categories.Remove(ent);
            await _db.SaveChangesAsync();
            return true;
        }
    }

