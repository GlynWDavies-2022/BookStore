using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStore.API.Filters;

public class BookResultFilterAttribute : ResultFilterAttribute
{
    public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var resultFromAction = context.Result as ObjectResult;

        if (resultFromAction?.Value is null || resultFromAction.StatusCode < 200 || resultFromAction.StatusCode >= 300)
        {
            await next();

            return;
        }

        resultFromAction.Value = // Add mapping code

        await next();
    }
}
