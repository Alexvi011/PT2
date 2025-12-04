// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.Litigation;

namespace Presentation.Endpoints.LitigationEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.LitigationControllerName)]
[Route(Routing.LitigationControllerRoute)]
[SwaggerTag(Routing.LitigationControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class ConcludeLitigationEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(ConcludeLitigationEndpoint);

    private readonly Type _endpointInfo = typeof(ConcludeLitigationEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpPatch("{litigationId:int}/conclude"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Concluye un registro de expediente de lo contencioso.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int litigationId,
        IHandler<ConcludeLitigationUseCase, bool> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        ConcludeLitigationUseCase useCase = new(litigationId);

        ApiResponse<bool> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
