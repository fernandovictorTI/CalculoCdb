using System.Text.Json;
using CalculoCDB.Api.Configuration;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Api.Configuration;

public class GlobalErrorHandlingMiddlewareTests
{
    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static GlobalErrorHandlingMiddleware CreateMiddleware(RequestDelegate next) =>
        new(next, NullLogger<GlobalErrorHandlingMiddleware>.Instance);

    private static async Task<JsonElement> ReadResponseBodyAsJson(HttpContext context)
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return JsonSerializer.Deserialize<JsonElement>(body);
    }

    [Fact]
    public async Task InvokeAsync_WithNoException_CallsNextDelegate()
    {
        // Arrange
        var nextCalled = false;
        var next       = new RequestDelegate(_ => { nextCalled = true; return Task.CompletedTask; });
        var middleware  = CreateMiddleware(next);
        var context    = CreateContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task InvokeAsync_WithNoException_DoesNotAlterStatusCode()
    {
        // Arrange
        var next      = new RequestDelegate(_ => Task.CompletedTask);
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.ShouldBe(StatusCodes.Status200OK);
    }

    [Fact]
    public async Task InvokeAsync_WithValidationException_Returns400()
    {
        // Arrange
        var failures  = new[] { new ValidationFailure("Value", "O valor deve ser maior que zero.") };
        var next      = new RequestDelegate(_ => throw new ValidationException(failures));
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task InvokeAsync_WithValidationException_WritesValidationErrorTypeToBody()
    {
        // Arrange
        var failures  = new[] { new ValidationFailure("Value", "O valor deve ser maior que zero.") };
        var next      = new RequestDelegate(_ => throw new ValidationException(failures));
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);
        var body = await ReadResponseBodyAsJson(context);

        // Assert
        body.GetProperty("type").GetString().ShouldBe("ValidationError");
    }

    [Fact]
    public async Task InvokeAsync_WithValidationException_WritesErrorsGroupedByPropertyToBody()
    {
        // Arrange
        var failures = new[]
        {
            new ValidationFailure("Amount",  "O valor deve ser maior que zero."),
            new ValidationFailure("Months", "O prazo em meses deve ser maior que 1.")
        };
        var next      = new RequestDelegate(_ => throw new ValidationException(failures));
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);
        var body = await ReadResponseBodyAsJson(context);

        // Assert
        var errors = body.GetProperty("errors");
        errors.GetProperty("Amount").EnumerateArray().First().GetString()
            .ShouldBe("O valor deve ser maior que zero.");
        errors.GetProperty("Months").EnumerateArray().First().GetString()
            .ShouldBe("O prazo em meses deve ser maior que 1.");
    }

    [Fact]
    public async Task InvokeAsync_WithUnhandledException_Returns500()
    {
        // Arrange
        var next      = new RequestDelegate(_ => throw new InvalidOperationException("boom"));
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
    }

    [Fact]
    public async Task InvokeAsync_WithUnhandledException_WritesInternalServerErrorTypeToBody()
    {
        // Arrange
        var next      = new RequestDelegate(_ => throw new InvalidOperationException("boom"));
        var middleware = CreateMiddleware(next);
        var context   = CreateContext();

        // Act
        await middleware.InvokeAsync(context);
        var body = await ReadResponseBodyAsJson(context);

        // Assert
        body.GetProperty("type").GetString().ShouldBe("InternalServerError");
    }
}
