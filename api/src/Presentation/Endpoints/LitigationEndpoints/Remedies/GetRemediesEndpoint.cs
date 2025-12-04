// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Litigation.Remedies;
using Domain.Models.Litigation.Views;

namespace Presentation.Endpoints.LitigationEndpoints.Remedies;

[ApiVersion(1)]
[ControllerName(Routing.LitigationControllerName)]
[Route(Routing.LitigationControllerRoute)]
[SwaggerTag(Routing.LitigationControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetRemediesEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetRemediesEndpoint);

    private readonly Type _endpointInfo = typeof(GetRemediesEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("{litigationId:int}/remedies"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViRemedyDetail>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los datos de los registros de medios de impugnación.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int litigationId,
        IHandler<GetRemediesUseCase, List<ViRemedyDetail>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetRemediesUseCase useCase = new(litigationId);

        ApiResponse<List<ViRemedyDetail>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
