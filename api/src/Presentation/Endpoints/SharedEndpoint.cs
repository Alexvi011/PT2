// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Net;
using Domain.Models.Session;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Presentation.Endpoints;

[ApiController]
public abstract class SharedEndpoint(IJwtBearerProvider jwtProvider) : ControllerBase
{
    protected static bool IsEndpointDeprecated(Type endpointInfo, string endpointVersion)
    {
        MethodInfo? method = endpointInfo.GetMethod(endpointVersion);

        if (method is null)
            return true;

        Attribute? obsoleteAttribute = Attribute.GetCustomAttribute(method, typeof(ObsoleteAttribute));

        return obsoleteAttribute is not null;
    }

    protected ObjectResult DeprecatedResponse(string endpointName, string endpointVersion)
    {
        ApiResponse<string> response = GenerateError(endpointName, endpointVersion, "This version is deprecated and cannot be used.");

        SetContextResponse(HttpStatusCode.Gone, string.Empty);

        return new ObjectResult(response);
    }

    protected ObjectResult ModelErrorResponse(string endpointName, string endpointVersion)
    {
        string message = GetModelStateError();

        ApiResponse<string> response = GenerateError(endpointName, endpointVersion, message);

        SetContextResponse(HttpStatusCode.UnprocessableEntity, string.Empty);

        return new ObjectResult(response);
    }

    protected ObjectResult EndpointResponse<TData>(ApiResponse<TData> response, ViSession? session)
    {
        string token = response.ErrorId.Equals(ApiErrorKey.None) ? jwtProvider.GenerateToken(session) : string.Empty;

        SetContextResponse(response.ErrorId, token);

        return new ObjectResult(response);
    }

    protected ObjectResult EndpointResponse<TBody>(ApiResponse<TBody> response)
    {
        string token = response.ErrorId.Equals(ApiErrorKey.None) ? jwtProvider.GenerateToken() : string.Empty;

        SetContextResponse(response.ErrorId, token);

        return new ObjectResult(response);
    }

    private string GetModelStateError()
    {
        IEnumerable<ModelErrorCollection> modelErrors = ModelState.Select(x => x.Value!.Errors);

        ModelErrorCollection? modelError = modelErrors.FirstOrDefault(x => x.Count > 0);

        if (modelError == null)
            return "Model error collection";

        ModelError? error = modelError.FirstOrDefault();

        return error == null ? "Model error" : error.ErrorMessage;
    }

    private static ApiResponse<string> GenerateError(string endpointName, string endpointVersion, string message)
    {
        ApiError error = ApiError.Validation($"{endpointName}.{endpointVersion}", message);

        return ApiResponse.Failure<string>(error);
    }

    private void SetContextResponse(ApiErrorKey errorType, string token)
    {
        HttpStatusCode statusCode = errorType switch
        {
            ApiErrorKey.None => HttpStatusCode.OK,
            ApiErrorKey.Authentication => HttpStatusCode.Unauthorized,
            ApiErrorKey.Authorization => HttpStatusCode.Forbidden,
            ApiErrorKey.Availability => HttpStatusCode.Locked,
            ApiErrorKey.Validation => HttpStatusCode.UnprocessableEntity,
            ApiErrorKey.Absence or ApiErrorKey.Duplication => HttpStatusCode.Conflict,
            _ => HttpStatusCode.BadRequest
        };

        SetContextResponse(statusCode, token);
    }

    private void SetContextResponse(HttpStatusCode statusCode, string token)
    {
        HttpContext.Response.StatusCode = (int)statusCode;

        if (!string.IsNullOrWhiteSpace(token))
            HttpContext.Response.Headers.Append(Routing.TokenJwtHeaderName, token);
    }
}
