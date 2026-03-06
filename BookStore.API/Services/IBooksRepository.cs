using BookStore.API.Entities;

namespace BookStore.API.Services;

public interface IBooksRepository
{
    // --------------------------------------------------------------------------------------------
    // Notes
    // --------------------------------------------------------------------------------------------

    // - If the method returns a Task we name the method ...Async.
    // - We don't include the async keywork in a method definition in an interface.

    // --------------------------------------------------------------------------------------------

    public IEnumerable<Book> GetBooks();
    public Task<IEnumerable<Book>> GetBooksAsync();
    public Book? GetBook(Guid id);
    public Task<Book?> GetBookAsync(Guid id);
}
