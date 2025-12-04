// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Endpoints;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
internal sealed class AuthenticationAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        ClaimsPrincipal user = context.HttpContext.User;

        if (user.Identity is { IsAuthenticated: true })
            return;

        ApiError error = ApiError.Authentication();

        ApiResponse<string> bodyResponse = ApiResponse.Failure<string>(error);

        context.Result = new JsonResult(bodyResponse)
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
    }
}
