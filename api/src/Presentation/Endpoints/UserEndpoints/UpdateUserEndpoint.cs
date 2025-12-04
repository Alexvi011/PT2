// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.User;
using Domain.Models.User;

namespace Presentation.Endpoints.UserEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.UserControllerName)]
[Route(Routing.UserControllerRoute)]
[SwaggerTag(Routing.UserControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class UpdateUserEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(UpdateUserEndpoint);

    private readonly Type _endpointInfo = typeof(UpdateUserEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPut("{userId:int}"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Actualiza un registro de usuario.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int userId, [FromBody] UpdateUserRequest request,
        IHandler<UpdateUserUseCase, bool> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        UpdateUserUseCase useCase = new(userId, request);

        ApiResponse<bool> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
