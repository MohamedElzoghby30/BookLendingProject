using BookLending.Core.common;
using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Infrastructure.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IQueryable<BookCategory> GetAll()
           => _context.BookCategories.AsQueryable();
        public async Task<BookCategory?> GetByIdAsync(int id)
           => await _context.BookCategories.FindAsync(id);
        public async Task<bool> UpdateCategoryAsync(BookCategory model)
        {
            var category = await _context.BookCategories.FindAsync(model.Id);
            if (category == null)
                return false;

            category.Name = model.Name;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResultDto> DeleteCategoryAsync(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);
            if (category == null)
                return ResultDto.Failure("Category not found.");

            
            bool hasBooks = await _context.Books.AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
                return ResultDto.Failure("Cannot delete category because it contains books.");

            _context.BookCategories.Remove(category);
            await _context.SaveChangesAsync();
            return ResultDto.SuccessResult("Category deleted successfully.");
        }
        public async Task<int> AddCategoryAsync(BookCategory category)
        {
            _context.BookCategories.Add(category);
            await _context.SaveChangesAsync();
            return category.Id;
        }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _context.BookCategories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }
    }
}
