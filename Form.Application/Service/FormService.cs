using Form.Application.Dto;
using Form.Application.Interface;
using Form.Domain.Entities;
using Form.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Form.Application.Services
{
    public class FormService : IFormService
    {
        private readonly ApplicationDbcontext _context;

        public FormService(ApplicationDbcontext context)
        {
            _context = context;
        }

        public async Task<List<FormDto>> GetAllAsync()
        {
            var entities = await _context.Forms
                .AsNoTracking()
                .ToListAsync();

            return entities.Select(FormDto.FromEntity).ToList();
        }

        public async Task<FormDto?> GetByIdAsync(Guid id)
        {
            var entity = await _context.Forms
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (entity == null)
                return null;

            return FormDto.FromEntity(entity);
        }

        public async Task<FormDto> CreateAsync(FormDto dto)
        {
            var entity =  dto.ToEntity();

            _context.Forms.Add(entity);
            await _context.SaveChangesAsync();

            return FormDto.FromEntity(entity);

        }

        public async Task<FormDto?> UpdateAsync(Guid id, FormDto dto)
        {
            var entity = await _context.Forms.FindAsync(id);
            if (entity == null)
                return null;

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.RollNumber = dto.RollNumber;

            await _context.SaveChangesAsync();

            return FormDto.FromEntity(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Forms.FindAsync(id);
            if (entity == null)
                return false;

            _context.Forms.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        } 
    }
}