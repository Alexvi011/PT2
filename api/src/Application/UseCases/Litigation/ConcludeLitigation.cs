// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Keys;

namespace Application.UseCases.Litigation;

public sealed class ConcludeLitigationUseCase(int litigationId) : IUseCase<bool>
{
    public int LitigationId { get; } = litigationId;

    public LitigationStatusKey Status { get; } = LitigationStatusKey.Concluded;
}

internal sealed class ConcludeLitigationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<ConcludeLitigationUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(ConcludeLitigationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Update, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        bool concludeResult = await litigationRepository.UpdateRecord(useCase.LitigationId, (short)useCase.Status, cancellationToken);

        return concludeResult
            ? ApiResponse.Success(true, LitigationMessages.ConcludeSuccess)
            : ApiResponse.Failure<bool>(LitigationMessages.ConcludeFail);
    }
}
