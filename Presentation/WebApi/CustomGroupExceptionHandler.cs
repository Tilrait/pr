using Application.Features.CustomGroupMembers;
using Application.Features.CustomGroups;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WebApi;

public sealed class CustomGroupExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            ValidationException =>
                StatusCodes.Status400BadRequest,

            CustomGroupNotFoundException or CustomGroupMemberNotFoundException =>
                StatusCodes.Status404NotFound,

            CustomGroupNameConflictException or CustomGroupMemberAlreadyExistsException =>
                StatusCodes.Status409Conflict,

            _ => 0
        };

        if (status == 0)
        {
            return false;
        }

        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = status switch
            {
                400 => "Validation failed",
                404 => "Custom group not found",
                _ => "Conflict"
            },
            Detail = exception.Message
        };

        if (exception is ValidationException validation)
        {
            problem.Extensions["errors"] = validation.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(e => e.ErrorMessage).ToArray());
        }

        await context.Response.WriteAsJsonAsync(
            problem,
            cancellationToken);

        return true;
    }
}
