using BookStoreApi.Repositories;
using BookStoreApi.Models;
using BookStoreApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Book>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Book> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public async Task<Book> CreateAsync(Book book)
    {
        await _repository.AddAsync(book);
        return book;
    }
    public async Task<Book> UpdateAsync(int id, Book book)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return null;
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Price = book.Price;
        await _repository.UpdateAsync(existing);
        return existing;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        return true;
    }

    public IQueryable<Book> GetBooksQueryable()
    {
        return _repository.GetBooksQueryable();
    }

    public Task<IEnumerable<Book>> SearchByNameAsync(string name) => _repository.SearchByNameAsync(name);
}