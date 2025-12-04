// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Profile;
using Domain.Models.Profile;

namespace Presentation.Endpoints.ProfileEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.ProfileControllerName)]
[Route(Routing.ProfileControllerRoute)]
[SwaggerTag(Routing.ProfileControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class CreateProfileEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(CreateProfileEndpoint);

    private readonly Type _endpointInfo = typeof(CreateProfileEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPost, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Crea un registro de perfil con los accesos habilitados.")]
    public async Task<IActionResult> Version_1(
        [FromBody] ProfileRequest request,
        IHandler<CreateProfileUseCase, int> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        CreateProfileUseCase useCase = new(request);

        ApiResponse<int> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
