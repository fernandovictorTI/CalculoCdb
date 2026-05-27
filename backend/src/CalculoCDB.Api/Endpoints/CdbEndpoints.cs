using CalculoCDB.Application.Commands;
using CalculoCDB.Application.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace CalculoCDB.Api.Endpoints;

public static class CdbEndpoints
{
    public static void MapCdbEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/investments/cdb").WithTags("cdb");

        group.MapPost("calculate", async Task<Ok<CdbCalculationResponse>> (CalculateCdbCommand request, CancellationToken ct, IMessageBus mediator) =>
        {
            var result = await mediator.InvokeAsync<CdbCalculationResponse>(request, ct);
            return TypedResults.Ok(result);
        })
        .WithName("CalculateCdb");
    }
}
