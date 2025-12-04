// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Litigation;
using Domain.Models.Litigation.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Presentation.Endpoints.LitigationEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.LitigationControllerName)]
[Route(Routing.LitigationControllerRoute)]
[SwaggerTag(Routing.LitigationControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetLitigationsEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetLitigationsEndpoint);

    private readonly Type _endpointInfo = typeof(GetLitigationsEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViGrid<ViLitigation>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de expediente de lo contencioso para el grid de consulta.")]
    public async Task<IActionResult> Version_1(
        [FromQuery] string? sh, [FromQuery] string? sc, [FromQuery] SortDirectionKey sd, [FromQuery] short pn, [FromQuery] short ps,
        IHandler<GetLitigationsUseCase, ViGrid<ViLitigation>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetLitigationsUseCase useCase = new(sh, sc, sd, pn, ps);

        ApiResponse<ViGrid<ViLitigation>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
