// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Litigation;
using Domain.Models.Litigation.Requests;

namespace Presentation.Endpoints.LitigationEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.LitigationControllerName)]
[Route(Routing.LitigationControllerRoute)]
[SwaggerTag(Routing.LitigationControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class CreateIdentificationEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(CreateIdentificationEndpoint);

    private readonly Type _endpointInfo = typeof(CreateIdentificationEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPost("{litigationId:int}/identifications"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Crea un registro de identificación de expediente de lo contencioso.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int litigationId,
        [FromBody] IdentificationRequest request,
        IHandler<CreateIdentificationUseCase, int> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        CreateIdentificationUseCase useCase = new(litigationId, request);

        ApiResponse<int> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
