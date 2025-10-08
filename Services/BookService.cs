using BookStoreApi.Repositories;
using BookStoreApi.Models;
using BookStoreApi.Services;
using AutoMapper;
using BookStoreApi.DTO;
using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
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

   
    public async Task<PagedResponse<BookDto>> GetPagedBooksAsync(
        int page = 1, int pageSize = 5,
        string? title = null, string? author = null)
    {
        var query = _repository.GetBooksQueryable();

        // Applying filters
        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.Contains(title));

        if (!string.IsNullOrEmpty(author))
            query = query.Where(b => b.Author.Contains(author));

        // Total items
        var totalItems = await query.CountAsync();

        // Total pages
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        // Pagination
        var books = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var bookDtos = _mapper.Map<IEnumerable<BookDto>>(books);

        return new PagedResponse<BookDto>
        {
            TotalItems = totalItems,
            TotalPages = totalPages,
            CurrentPage = page,
            PageSize = pageSize,
            Items = bookDtos
        };
    }
}
