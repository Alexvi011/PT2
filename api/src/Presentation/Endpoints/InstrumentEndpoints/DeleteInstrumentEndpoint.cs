// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Instrument;

namespace Presentation.Endpoints.InstrumentEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.InstrumentControllerName)]
[Route(Routing.InstrumentControllerRoute)]
[SwaggerTag(Routing.InstrumentControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class DeleteInstrumentEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(DeleteInstrumentEndpoint);

    private readonly Type _endpointInfo = typeof(DeleteInstrumentEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpDelete("{instrumentId:int}"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Elimina un registro de instrumentos jurídicos.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int instrumentId,
        IHandler<DeleteInstrumentUseCase, bool> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        DeleteInstrumentUseCase useCase = new(instrumentId);

        ApiResponse<bool> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}

