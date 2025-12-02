using BookLending.Core.common;
using BookLending.Core.DTOs;
using BookLending.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.Interfaces
{
    public interface IBookRepository
    {
        IQueryable<Book> GetBooks();
        Task<int> AddBookAsync(Book book);
        Task<ResultDto> UpdateBookAsync(UpdateBookRequest model);
        Task<ResultDto> DeleteBookAsync(int id);

    }
}
