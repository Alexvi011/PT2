// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Instrument;
using Domain.Models.Instrument.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Presentation.Endpoints.InstrumentEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.InstrumentControllerName)]
[Route(Routing.InstrumentControllerRoute)]
[SwaggerTag(Routing.InstrumentControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetInstrumentsEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetInstrumentsEndpoint);

    private readonly Type _endpointInfo = typeof(GetInstrumentsEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet, MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViGrid<ViInstrument>>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene los registros de los instrumentos jurídicos de lo corporativo para el grid de consulta.")]
    public async Task<IActionResult> Version_1(
    [FromQuery] string? sh, [FromQuery] string? sc, [FromQuery] SortDirectionKey sd, [FromQuery] short pn, [FromQuery] short ps,
    IHandler<GetInstrumentsUseCase, ViGrid<ViInstrument>> sender,
    CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetInstrumentsUseCase useCase = new(sh, sc, sd, pn, ps);

        ApiResponse<ViGrid<ViInstrument>> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
