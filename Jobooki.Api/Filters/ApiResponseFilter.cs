using Jobooki.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jobooki.Api.Filters;

public class ApiResponseFilter : IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception != null)
            return;

        if (context.Result is ObjectResult objectResult)
        {
            context.Result = new ObjectResult(
                ApiResponse<object>.Ok(objectResult.Value))
            {
                StatusCode = objectResult.StatusCode
            };
        }
        else if (context.Result is EmptyResult)
        {
            context.Result = new OkObjectResult(
                ApiResponse<string>.Ok("Success"));
        }
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
    }
}