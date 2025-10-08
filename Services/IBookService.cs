using BookStoreApi.DTO;

namespace BookStoreApi.Services;
using BookStoreApi.Models;

public interface IBookService
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book> GetByIdAsync(int id);
    Task<Book> CreateAsync(Book book);
    Task<Book> UpdateAsync(int id, Book book);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Book>> SearchByNameAsync(string name);

    IQueryable<Book> GetBooksQueryable();
    Task<PagedResponse<BookDto>> GetPagedBooksAsync(int page = 1, int pageSize = 5, string? title = null, string? author = null);

}