// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Application.Infrastructure;

public interface IHandler<in TUseCase, TResponse> where TUseCase : IUseCase<TResponse>
{
    Task<ApiResponse<TResponse>> Handle(TUseCase useCase, CancellationToken cancellationToken);
}
