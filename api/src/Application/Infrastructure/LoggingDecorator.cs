// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace Application.Infrastructure;

internal static class LoggingDecorator
{
    internal sealed class Handler<TUseCase, TResponse>(
        IHandler<TUseCase, TResponse> innerHandler,
        ILogger<Handler<TUseCase, TResponse>> logger)
        : IHandler<TUseCase, TResponse>
        where TUseCase : IUseCase<TResponse>
    {
        public async Task<ApiResponse<TResponse>> Handle(TUseCase useCase, CancellationToken cancellationToken)
        {
            Type useCaseType = typeof(TUseCase);

            string data = JsonSerializer.Serialize(useCase);

            logger.LogInformation("Processing: {UseCaseName} with data: {UseCaseData}", useCaseType.Name, data);

            ApiResponse<TResponse> result = await innerHandler.Handle(useCase, cancellationToken);

            if (result.ErrorId.Equals(ApiErrorKey.None))
                logger.LogInformation("The {UseCaseName} completed successfully.", useCaseType.Name);
            else
                using (LogContext.PushProperty("Error", result.Code, true))
                    logger.LogError("The {UseCaseName} \n               failed with error: {ErrorDescription}", useCaseType.FullName, result.Description);

            return result;
        }
    }
}
