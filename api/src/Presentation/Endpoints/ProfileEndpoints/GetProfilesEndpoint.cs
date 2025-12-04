// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Profile;
using Domain.Models.Profile;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Presentation.Endpoints.ProfileEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.ProfileControllerName)]
[Route(Routing.ProfileControllerRoute)]
[SwaggerTag(Routing.ProfileControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetProfilesEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetProfilesEndpoint);

    private readonly Type _endpointInfo = typeof(GetProfilesEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViGrid<ViProfile>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de perfiles para el grid de consulta.")]
    public async Task<IActionResult> Version_1(
        [FromQuery] string? sh, [FromQuery] string? sc, [FromQuery] SortDirectionKey sd, [FromQuery] short pn, [FromQuery] short ps,
        IHandler<GetProfilesUseCase, ViGrid<ViProfile>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetProfilesUseCase useCase = new(sh, sc, sd, pn, ps);

        ApiResponse<ViGrid<ViProfile>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
