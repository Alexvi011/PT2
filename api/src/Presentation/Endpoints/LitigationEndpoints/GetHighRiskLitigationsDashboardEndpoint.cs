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
public sealed class GetHighRiskLitigationsDashboardEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetHighRiskLitigationsDashboardEndpoint);

    private readonly Type _endpointInfo = typeof(GetHighRiskLitigationsDashboardEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("dashboard/risk"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViHighRiskLitigations>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los datos del tablero de juicios de pasivo contingente con alto riesgo.")]
    public async Task<IActionResult> Version_1(
        IHandler<GetHighRiskLitigationsDashboardUseCase, List<ViHighRiskLitigations>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetHighRiskLitigationsDashboardUseCase useCase = new();

        ApiResponse<List<ViHighRiskLitigations>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
