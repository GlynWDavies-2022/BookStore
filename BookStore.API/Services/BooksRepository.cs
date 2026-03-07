using BookStore.API.DBContext;
using BookStore.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class BooksRepository : IBooksRepository
{
    private readonly BooksContext _context;

    public BooksRepository(BooksContext context)
    {
        _context = context;
    }

    public Book? GetBook(Guid id)
    {
        return _context.Books.FirstOrDefault(book => book.Id == id);
    }

    public async Task<Book?> GetBookAsync(Guid id)
    {
        return await _context.Books
            .Include(book => book.Author)
            .FirstOrDefaultAsync(book => book.Id == id);
    }

    public IEnumerable<Book> GetBooks()
    {
        return _context.Books
            .Include(book => book.Author)
            .ToList();
    }

    public async Task<IEnumerable<Book>> GetBooksAsync()
    {
        return await _context.Books
            .Include(book => book.Author)
            .ToListAsync();
    }
}
