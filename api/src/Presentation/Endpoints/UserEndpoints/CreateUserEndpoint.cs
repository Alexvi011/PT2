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
public sealed class CreateUserEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(CreateUserEndpoint);

    private readonly Type _endpointInfo = typeof(CreateUserEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPost, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Crea un registro de usuario.")]
    public async Task<IActionResult> Version_1(
        [FromBody] CreateUserRequest request,
        IHandler<CreateUserUseCase, int> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        CreateUserUseCase useCase = new(request);

        ApiResponse<int> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
