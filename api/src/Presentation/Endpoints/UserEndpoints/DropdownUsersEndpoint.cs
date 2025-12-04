// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.User;
using Domain.Shared.Views;

namespace Presentation.Endpoints.UserEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.UserControllerName)]
[Route(Routing.UserControllerRoute)]
[SwaggerTag(Routing.UserControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class DropdownUsersEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(DropdownUsersEndpoint);

    private readonly Type _endpointInfo = typeof(DropdownUsersEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("dropdown"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViDropdown>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de usuarios para una lista desplegable (dropdown list).")]
    public async Task<IActionResult> Version_1(
        IHandler<DropdownUsersUseCase, List<ViDropdown>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        DropdownUsersUseCase useCase = new();

        ApiResponse<List<ViDropdown>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
