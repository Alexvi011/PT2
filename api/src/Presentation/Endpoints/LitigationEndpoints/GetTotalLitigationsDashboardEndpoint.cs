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
public sealed class GetTotalLitigationsDashboardEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetTotalLitigationsDashboardEndpoint);

    private readonly Type _endpointInfo = typeof(GetTotalLitigationsDashboardEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("dashboard/total"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViTotalLitigations>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los datos del tablero de juicios totales.")]
    public async Task<IActionResult> Version_1(
        IHandler<GetTotalLitigationsDashboardUseCase, List<ViTotalLitigations>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetTotalLitigationsDashboardUseCase useCase = new();

        ApiResponse<List<ViTotalLitigations>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
