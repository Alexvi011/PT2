// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Profile;
using Domain.Shared.Views;

namespace Presentation.Endpoints.ProfileEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.ProfileControllerName)]
[Route(Routing.ProfileControllerRoute)]
[SwaggerTag(Routing.ProfileControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class DropdownProfilesEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(DropdownProfilesEndpoint);

    private readonly Type _endpointInfo = typeof(DropdownProfilesEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("dropdown"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViDropdown>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de perfiles para una lista desplegable (dropdown list).")]
    public async Task<IActionResult> Version_1(
        IHandler<DropdownProfilesUseCase, List<ViDropdown>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        DropdownProfilesUseCase useCase = new();

        ApiResponse<List<ViDropdown>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
