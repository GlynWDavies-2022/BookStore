namespace BookStore.API.Models;

public class BookDTO
{
    public Guid Id { get; set; }

    public string AuthorName { get; set; }

    public string Title { get; set; }

    public string? Description { get; set; }

    public BookDTO(Guid id,
        string authorName,
        string title,
        string? description)
    {
        Id = id;
        AuthorName = authorName;
        Title = title;
        Description = description;
    }
}
