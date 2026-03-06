using BookStore.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBooksRepository _booksRepository;

    public BooksController(IBooksRepository booksRepository)
    {
        _booksRepository = booksRepository ?? throw new ArgumentNullException(nameof(booksRepository));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _booksRepository.GetBooksAsync();

        if (books == null)
        {
            return NotFound();
        }

        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var book = await _booksRepository.GetBookAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }
}