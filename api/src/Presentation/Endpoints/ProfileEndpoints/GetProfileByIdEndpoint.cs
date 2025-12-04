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
public sealed class GetProfileByIdEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetProfileByIdEndpoint);

    private readonly Type _endpointInfo = typeof(GetProfileByIdEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("{profileId:int}"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViProfileDetail>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene la información detallada de un registro de perfiles.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int profileId,
        IHandler<GetProfileByIdUseCase, ViProfileDetail> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetProfileByIdUseCase useCase = new(profileId);

        ApiResponse<ViProfileDetail> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
