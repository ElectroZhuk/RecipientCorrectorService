using Application.Exceptions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Exceptions;

public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetailsContext CreateExtendedContext(Dictionary<string, object?> extensions) =>
            new()
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails()
                {
                    Type = exception.GetType().Name,
                    Title = "An error occured",
                    Detail = exception.Message,
                    Extensions = extensions
                }
            };
        
        (int code, ProblemDetailsContext problemDetailsContext) = exception switch
        {
            InvalidEmailAddressException ex => (StatusCodes.Status400BadRequest, CreateExtendedContext(new()
            {
                ["email"] = ex.Address
            })),

            InvalidEmailDomainException ex => (StatusCodes.Status400BadRequest, CreateExtendedContext(new()
            {
                ["domain"] = ex.Domain
            })),

            RuleDomainMismatch ex => (StatusCodes.Status409Conflict, CreateExtendedContext(new()
            {
                ["ruleDomain"] = ex.RuleDomain,
                ["emailDomain"] = ex.EmailDomain
            })),

            RuleAlreadyExistException ex => (StatusCodes.Status409Conflict, CreateExtendedContext(new()
            {
                ["domain"] = ex.Domain
            })),

            RuleNotFoundByDomainException ex => (StatusCodes.Status404NotFound, CreateExtendedContext(new()
            {
                ["domain"] = ex.Domain
            })),

            RuleNotFoundByIdException ex => (StatusCodes.Status404NotFound, CreateExtendedContext(new()
            {
                ["id"] = ex.Id
            })),

            _ => (StatusCodes.Status500InternalServerError, new()
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails()
                {
                    Type = "Internal error",
                    Title = "An error occured",
                    Detail = "An error occured"
                }
            })
        };

        httpContext.Response.StatusCode = code;
            
        return await problemDetailsService.TryWriteAsync(problemDetailsContext);
    }
}