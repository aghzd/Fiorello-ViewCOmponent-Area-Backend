using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAsync()
        {
            return await _context.Categories.OrderByDescending(m=>m.Id).Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllUIAsync()
        {
            return await _context.Categories.Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
        }
    }
}