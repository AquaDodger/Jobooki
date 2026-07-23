using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Text.Json;
using System.Threading.Tasks;
using Jobooki.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Jobooki.Api.Middlewares;

public class GlobalExceptionHandlerMiddleware : IMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteResponse(context, 403, ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            await WriteResponse(context, 404, ex.Message);
        }
        catch (ArgumentException ex)
        {
            await WriteResponse(context, 400, ex.Message);
        }
        catch (Exception ex)
        {
            await WriteResponse(context, 500, ex.Message);
        }
    }

    private static async Task WriteResponse(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.StatusCode = statusCode;

        context.Response.ContentType = "application/json";

        var response = new ApiResponse<object>(
            false,
            null,
            message);

        await context.Response.WriteAsJsonAsync(response);
    }
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = ex switch
            {
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                ArgumentException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            await context.Response.WriteAsJsonAsync(new
            {
                Message = ex.Message,
                InnerException = ex.InnerException?.Message
            });
        }
    }
}