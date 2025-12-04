// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.UseCases.User;
using Domain.Models.User;

namespace Presentation.Endpoints.UserEndpoints;

[ApiVersion(1)]
[ControllerName(Routing.UserControllerName)]
[Route(Routing.UserControllerRoute)]
[SwaggerTag(Routing.UserControllerDescription)]
[EnableRateLimiting(Routing.PolicyNameByUser)]
[Authentication]
public sealed class ValidateUserEndpoint(IJwtBearerProvider jwtProvider) : SharedEndpoint(jwtProvider)
{
    #region setup

    private const string EndpointName = nameof(GetUserByIdEndpoint);

    private readonly Type _endpointInfo = typeof(GetUserByIdEndpoint);

    private const string V1 = nameof(Version_1);

    #endregion

    [HttpGet("{employeeId:int}/validate"), MapToApiVersion(1)]
    [Consumes("application/json"), Produces("application/json")]
    [ProducesResponseType(typeof(ApiResponse<ViUserDetail>), StatusCodes.Status200OK)]
    [EndpointSummary("Valida y obtiene la información detallada de un registro de usuarios de acuerdo a su número de empleado.")]
    public async Task<IActionResult> Version_1(
        [FromRoute] int employeeId,
        IHandler<ValidateUserUseCase, ViUserDetail> sender,
        CancellationToken cancellationToken)
    {
        if (IsEndpointDeprecated(_endpointInfo, V1))
            return DeprecatedResponse(EndpointName, V1);

        if (!ModelState.IsValid)
            return ModelErrorResponse(EndpointName, V1);

        ValidateUserUseCase useCase = new(employeeId);

        ApiResponse<ViUserDetail> result = await sender.Handle(useCase, cancellationToken);

        return EndpointResponse(result);
    }
}
