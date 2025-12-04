// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Response;

public record ApiResponse
{
    public string Code { get; }

    public string Description { get; }

    public ApiErrorKey ErrorId { get; }

    protected ApiResponse(ApiSuccess? success, ApiError error)
    {
        bool isSuccess = success is not null && error.Type.Equals(ApiErrorKey.None);

        Code = isSuccess ? success!.Code : error.Code;

        Description = isSuccess ? success!.Description : error.Description;

        ErrorId = error.Type;
    }

    public static ApiResponse<TData> Success<TData>(TData? data, ApiSuccess success) => new(data, success, ApiError.None);

    public static ApiResponse<TData> Failure<TData>(ApiError error) => new(default, null, error);
}

public sealed record ApiResponse<TData> : ApiResponse
{
    public TData? Data { get; init; }

    public ApiResponse(TData? data, ApiSuccess? success, ApiError error)
        : base(success, error)
    {
        Data = data;
    }
}
