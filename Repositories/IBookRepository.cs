using BookStoreApi.Models;

namespace BookStoreApi.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book> GetByIdAsync(int id);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int id);

    // Search by book title
    Task<IEnumerable<Book>> SearchByNameAsync(string name);
    
    IQueryable<Book> GetBooksQueryable();

}