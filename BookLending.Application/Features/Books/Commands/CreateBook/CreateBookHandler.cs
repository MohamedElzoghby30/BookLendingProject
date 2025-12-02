using AutoMapper;
using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Commands.CreateBook
{
    public class CreateBookHandler : IRequestHandler<CreateBookCommand, int>
    {
        private readonly IBookRepository _repo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;

        public CreateBookHandler(IBookRepository repo, ICategoryRepository categoryRepo, IMapper mapper)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            var categoryExists = await _categoryRepo.GetByIdAsync(model.CategoryId);
            if (categoryExists == null)
                throw new Exception("Category not found!");

            var book = _mapper.Map<Book>(request.Model);

           
            book.CreatedAt = DateTime.UtcNow;

            return await _repo.AddBookAsync(book);
        }
    }
}
