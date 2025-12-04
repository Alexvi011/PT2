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
public sealed class GetAccountsReceivableLitigationsDashboardEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetAccountsReceivableLitigationsDashboardEndpoint);

    private readonly Type _endpointInfo = typeof(GetAccountsReceivableLitigationsDashboardEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("dashboard/accounts"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<List<ViAccountsReceivableLitigations>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los datos del tablero de juicios de cuentas por cobrar.")]
    public async Task<IActionResult> Version_1(
        IHandler<GetAccountsReceivableLitigationsDashboardUseCase, List<ViAccountsReceivableLitigations>> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetAccountsReceivableLitigationsDashboardUseCase useCase = new();

        ApiResponse<List<ViAccountsReceivableLitigations>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
