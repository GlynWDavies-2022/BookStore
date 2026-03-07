using AutoMapper;
using BookStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStore.API.Filters;

public class BookResultFilter : IAsyncResultFilter
{
    private readonly IMapper _mapper;

    public BookResultFilter(IMapper mapper)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var resultFromAction = context.Result as ObjectResult;

        if (resultFromAction?.Value is null || resultFromAction.StatusCode < 200 || resultFromAction.StatusCode >= 300)
        {
            await next();

            return;
        }

        resultFromAction.Value = _mapper.Map<BookDTO>(resultFromAction.Value);

        await next();
    }
}
