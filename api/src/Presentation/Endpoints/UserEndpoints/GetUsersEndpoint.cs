// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.User;
using Domain.Models.User;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Presentation.Endpoints.UserEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.UserControllerName)]
[Route(Routing.UserControllerRoute)]
[SwaggerTag(Routing.UserControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetUsersEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetUsersEndpoint);

    private readonly Type _endpointInfo = typeof(GetUsersEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViGrid<ViUser>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de usuarios para el grid de consulta.")]
    public async Task<IActionResult> Version_1(
        [FromQuery] string? sh, [FromQuery] string? sc, [FromQuery] SortDirectionKey sd, [FromQuery] short pn, [FromQuery] short ps,
        IHandler<GetUsersUseCase, ViGrid<ViUser>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetUsersUseCase useCase = new(sh, sc, sd, pn, ps);

        ApiResponse<ViGrid<ViUser>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}

