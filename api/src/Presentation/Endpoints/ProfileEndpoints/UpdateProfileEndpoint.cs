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
public sealed class UpdateProfileEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(UpdateProfileEndpoint);

    private readonly Type _endpointInfo = typeof(UpdateProfileEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPut("{profileId:int}"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Actualiza un registro de perfil con los accesos habilitados.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int profileId, [FromBody] ProfileRequest request,
        IHandler<UpdateProfileUseCase, bool> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        UpdateProfileUseCase useCase = new(profileId, request);

        ApiResponse<bool> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
