// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation;

public sealed class GetLitigationByIdUseCase(int litigationId) : IUseCase<ViLitigationDetail>
{
    public int LitigationId { get; } = litigationId;
}

internal sealed class GetLitigationByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<GetLitigationByIdUseCase, ViLitigationDetail>
{
    public async Task<ApiResponse<ViLitigationDetail>> Handle(GetLitigationByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViLitigationDetail>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        ViLitigationDetail? data = await litigationRepository.GetRecordById(useCase.LitigationId, cancellationToken);

        return data is not null
        ? ApiResponse.Success(data, LitigationMessages.DetailSuccess)
        : ApiResponse.Failure<ViLitigationDetail>(LitigationMessages.NotFound(useCase.LitigationId));
    }
}
