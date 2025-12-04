// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Session;
using Domain.Models.Session;

namespace Presentation.Endpoints.SessionEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.SessionControllerName)]
[Route(Routing.SessionControllerRoute)]
[SwaggerTag(Routing.SessionControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByIp)]
public sealed class LoginEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(LoginEndpoint);

    private readonly Type _endpointInfo = typeof(LoginEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPost, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViSession>), StatusCodes.Status200OK)]
    [EndpointSummary("Inicio de sesión de usuario.")]
    public async Task<IActionResult> Version_1(
        [FromBody] LoginRequest request,
        IHandler<LoginUseCase, ViSession> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        LoginUseCase useCase = new(request);

        ApiResponse<ViSession> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result, result.Data);
    }
}
