// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Instrument;
using Domain.Models.Instrument.Requests;

namespace Presentation.Endpoints.InstrumentEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.InstrumentControllerName)]
[Route(Routing.InstrumentControllerRoute)]
[SwaggerTag(Routing.InstrumentControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class CreateGeneralInformationEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(CreateGeneralInformationEndpoint);

    private readonly Type _endpointInfo = typeof(CreateGeneralInformationEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPost("{instrumentId:int}/generalInformation"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Crea la sección de informacion general del instrumento juridico.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int instrumentId,
        [FromBody] CreateGeneralInformationRequest request,
        IHandler<CreateGeneralInformationUseCase, int> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        CreateGeneralInformationUseCase useCase = new(instrumentId, request);

        ApiResponse<int> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
