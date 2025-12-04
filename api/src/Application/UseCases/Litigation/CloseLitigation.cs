// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Keys;

namespace Application.UseCases.Litigation;

public sealed class CloseLitigationUseCase(int litigationId) : IUseCase<bool>
{
    public int LitigationId { get; } = litigationId;

    public LitigationStatusKey Status { get; } = LitigationStatusKey.Cancelled;
}

internal sealed class CloseLitigationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<CloseLitigationUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(CloseLitigationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Update, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        bool closeResult = await litigationRepository.UpdateRecord(useCase.LitigationId, (short)useCase.Status, cancellationToken);

        return closeResult
            ? ApiResponse.Success(true, LitigationMessages.CloseSuccess)
            : ApiResponse.Failure<bool>(LitigationMessages.CloseFail);
    }
}
