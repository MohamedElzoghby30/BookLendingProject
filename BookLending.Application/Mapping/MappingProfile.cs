using AutoMapper;
using BookLending.Core.DTOs;
using BookLending.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCategoryRequest, BookCategory>();
            CreateMap<BookCategory, CreateCategoryRequest>();
            CreateMap<BookCategory, CategoryDto>();

            
            CreateMap<CreateBookRequest, Book>()
                .ForMember(dest => dest.AvailableQuantity, opt => opt.MapFrom(src => src.StartQuantity));

            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<UpdateBookRequest, Book>();

          
            CreateMap<RegisterRequest, ApplicationUser>();
            CreateMap<ApplicationUser, AuthResponse>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id.ToString()));

           
            CreateMap<UserBookBorrowing, BorrowingDto>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Book.Category.Name));
        }
    }
}
