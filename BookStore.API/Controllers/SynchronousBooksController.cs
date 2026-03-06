using BookStore.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[Route("api/books/sync")]
[ApiController]
public class SynchronousBooksController : ControllerBase
{
    private readonly IBooksRepository _booksRepository;

    public SynchronousBooksController(IBooksRepository booksRepository)
    {
        _booksRepository = booksRepository ?? throw new ArgumentNullException(nameof(booksRepository));
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var books = _booksRepository.GetBooks();

        if (books == null)
        {
            return NotFound();
        }

        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var book = _booksRepository.GetBook(id);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }
}
