using AutoMapper;
using BookStore.API.Entities;
using BookStore.API.Models;

namespace BookStore.API.Profiles;

public class BooksProfile : Profile
{
    public BooksProfile()
    {
        CreateMap<Book, BookDTO>()
         .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src =>
             $"{src.Author.FirstName} {src.Author.LastName}"))
         .ConstructUsing(src => new BookDTO(src.Id,
             string.Empty,
             src.Title,
             src.Description));
    }
}
