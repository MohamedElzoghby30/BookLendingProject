using BookLending.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Borrowing.Commands.ReturnBook
{

    public class ReturnBookHandler : IRequestHandler<ReturnBookCommand, string>
    {
        private readonly IBorrowingRepository _borrowRepo;
        private readonly IBookRepository _bookRepo;

        public ReturnBookHandler(IBorrowingRepository borrowRepo, IBookRepository bookRepo)
        {
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
        }

        public async Task<string> Handle(ReturnBookCommand request, CancellationToken cancellationToken)
        {

            var book = await _bookRepo.GetBooks().FirstOrDefaultAsync(b => b.Id == request.BookId);
            if (book == null)
                throw new Exception("Book not found.");

            var borrowing = await _borrowRepo.GetActiveBorrowAsync(request.UserId, request.BookId);
            if (borrowing == null)
                throw new Exception("You do not have this book borrowed.");

            borrowing.ReturnAt = DateTime.UtcNow;

            book.AvailableQuantity++;

            await _borrowRepo.ReturnBookAsync(borrowing);

            return "Book returned successfully.";
        } 
    }
  }
