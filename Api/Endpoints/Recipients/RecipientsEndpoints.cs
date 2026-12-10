using Api.Dtos;
using Api.Mapping;
using Application.Services;

namespace Api.Endpoints.Recipients;

public static class RecipientsEndpoints
{
    public static void MapRecipientsEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/v1/api/recipients");

        group.MapPost("/correct", CorrectAsync);
    }

    private static async Task<CorrectRecipientsResponse> CorrectAsync(CorrectRecipientsRequest request, ICorrectRecipientsService service,
        CancellationToken cancellationToken)
    {
        var recipientsDto = request.ToApplication();

        var correctionResult = await service.Correct(recipientsDto, cancellationToken);

        var response = correctionResult.ToResponse(request);

        return response;
    }
}