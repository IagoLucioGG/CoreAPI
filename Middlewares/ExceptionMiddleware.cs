using System.ComponentModel;
using Core.Exceptions;
using Core.Models;

namespace Core.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException<object> ex)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;

                var response = ResponseModel<object>.Error(ex.Message, ex.Dados);

                await context.Response.WriteAsJsonAsync(response);
            }
            catch (ConflictException<object> ex)
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;

                var response = ResponseModel<object>.Error(ex.Message, ex.Dados);

                await context.Response.WriteAsJsonAsync(response);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var response = ResponseModel<object>.Error(ex.Message, null);

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}