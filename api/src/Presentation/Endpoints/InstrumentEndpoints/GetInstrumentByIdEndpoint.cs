// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Instrument;
using Domain.Models.Instrument.Views;

namespace Presentation.Endpoints.InstrumentEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.InstrumentControllerName)]
[Route(Routing.InstrumentControllerRoute)]
[SwaggerTag(Routing.InstrumentControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class GetInstrumentByIdEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetInstrumentByIdEndpoint);

    private readonly Type _endpointInfo = typeof(GetInstrumentByIdEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("{instrumentId:int}"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViInstrumentDetail>), StatusCodes.Status200OK)]
    [EndpointSummary("Obtiene la información detallada de un instrumento jurídico.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int instrumentId,
        IHandler<GetInstrumentByIdUseCase, ViInstrumentDetail> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        GetInstrumentByIdUseCase useCase = new(instrumentId);

        ApiResponse<ViInstrumentDetail> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}

