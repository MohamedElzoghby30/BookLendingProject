using BookLending.Core.common;
using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Borrowing.Commands.BorrowBook
{
    public class BorrowBookHandler : IRequestHandler<BorrowBookCommand, ResultDto>
    {
        private readonly IBookRepository _bookRepo;
        private readonly IBorrowingRepository _borrowRepo;

        public BorrowBookHandler(IBookRepository bookRepo, IBorrowingRepository borrowRepo)
        {
            _bookRepo = bookRepo;
            _borrowRepo = borrowRepo;
        }

        public async Task<ResultDto> Handle(BorrowBookCommand request, CancellationToken cancellationToken)
        {
          
            var book = await _bookRepo.GetBooks()
                                      .FirstOrDefaultAsync(x => x.Id == request.BookId);

            if (book == null)
                return ResultDto.Failure("Book not found.");


            if (book.AvailableQuantity <= 0)
                return ResultDto.Failure("Book is currently not available.");


            bool hasActiveBorrow = await _borrowRepo.UserHasActiveBorrowAsync(request.UserId);

            if (hasActiveBorrow)
                return ResultDto.Failure("You must return your current book before borrowing a new one.");

            book.AvailableQuantity--;

           
            var borrowing = new UserBookBorrowing
            {
                UserId = request.UserId,
                BookId = request.BookId,
                BorrowAt = DateTime.UtcNow,
                DueAt = DateTime.UtcNow.AddDays(7)
            };

            await _borrowRepo.AddBorrowAsync(borrowing);

            return ResultDto.SuccessResult("Book borrowed successfully.");
        }

    }
}
