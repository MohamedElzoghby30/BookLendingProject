using BookLending.Core.common;
using BookLending.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.Interfaces
{
    public interface ICategoryRepository
    {
        Task<int> AddCategoryAsync(BookCategory category);
        Task<bool> ExistsAsync(string name);
       
        Task<bool> UpdateCategoryAsync(BookCategory category);
        Task<ResultDto> DeleteCategoryAsync(int id);
        Task<BookCategory?> GetByIdAsync(int id);
        IQueryable<BookCategory> GetAll();
    }
}
