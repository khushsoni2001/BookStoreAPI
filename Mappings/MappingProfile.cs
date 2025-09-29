using AutoMapper;
using BookStoreApi.Models;
using BookStoreApi.DTO;
using Book = BookStoreApi.Models.Book;

namespace BookStoreApi.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookStoreApi.DTO.BookDto>();
            CreateMap<CreateBook, Book>();
            CreateMap<UpdateBook, Book>();
        }
    }
}