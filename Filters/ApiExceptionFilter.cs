using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaskApp.Application.Dtos;
using TaskApp.Application.Exceptions;

namespace TaskApp.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var traceId = context.HttpContext.TraceIdentifier;

            context.Result = context.Exception switch
            {
                ArgumentException exception => Error(400, exception.Message, traceId),
                BusinessRuleException exception => Error(400, exception.Message, traceId),
                NotFoundException exception => Error(404, exception.Message, traceId),
                _ => context.Result
            };

            if (context.Result is not null)
            {
                context.ExceptionHandled = true;
            }
        }

        private static ObjectResult Error(int statusCode, string message, string traceId)
        {
            return new ObjectResult(new ApiErrorResponse(statusCode, message, null, traceId))
            {
                StatusCode = statusCode
            };
        }
    }
}
