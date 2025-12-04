// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Litigation;
using Domain.Models.Litigation.Views;

namespace Presentation.Endpoints.LitigationEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.LitigationControllerName)]
[Route(Routing.LitigationControllerRoute)]
[SwaggerTag(Routing.LitigationControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetIdentificationByIdEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetIdentificationByIdEndpoint);

    private readonly Type _endpointInfo = typeof(GetIdentificationByIdEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("{litigationId:int}/identifications"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViIdentificationDetail>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene la información detallada de un registro de expedientes.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int litigationId,
        IHandler<GetIdentificationByIdUseCase, ViIdentificationDetail> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetIdentificationByIdUseCase useCase = new(litigationId);

        ApiResponse<ViIdentificationDetail> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
