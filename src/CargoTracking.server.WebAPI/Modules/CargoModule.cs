using CargoTracking.server.Application.Cargos;

using MediatR;

using TS.Result;

namespace CargoTracking.server.WebAPI.Modules;

public static class CargoModule
{
    public static void RegisterCargoRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/cargos").WithTags("cargos").RequireAuthorization();

        group.MapPost(string.Empty,
            async (ISender sender, CargoCreateCommand request, CancellationToken cancellatioNToken) =>
            {
                var response = await sender.Send(request, cancellatioNToken);
                return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
            })
            .Produces<Result<string>>()
            .WithName("CargoCreat");
    }
}
