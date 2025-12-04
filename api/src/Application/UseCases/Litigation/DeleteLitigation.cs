// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;

namespace Application.UseCases.Litigation;

public sealed class DeleteLitigationUseCase(int litigationId) : IUseCase<bool>
{
    public int LitigationId { get; } = litigationId;
}

internal sealed class DeleteLitigationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<DeleteLitigationUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(DeleteLitigationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Delete, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        bool deleteResult = await litigationRepository.DeleteRecord(useCase.LitigationId, cancellationToken);

        return deleteResult
            ? ApiResponse.Success(true, LitigationMessages.DeleteSuccess)
            : ApiResponse.Failure<bool>(LitigationMessages.DeleteFail);
    }
}
