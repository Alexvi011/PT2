// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Home;
using Domain.Models.Home;

namespace Presentation.Endpoints.HomeEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.HomeControllerName)]
[Route(Routing.HomeControllerRoute)]
[SwaggerTag(Routing.HomeControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetPermissionsEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetMenuEndpoint);

    private readonly Type _endpointInfo = typeof(GetMenuEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("permissions"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViPermission>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los permisos que el usuario tiene asignados de acuerdo a su perfil.")]
    public async Task<IActionResult> Version_1(
        IHandler<GetPermissionsUseCase, List<ViPermission>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetPermissionsUseCase useCase = new();

        ApiResponse<List<ViPermission>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
