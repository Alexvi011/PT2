// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation;

public sealed class GetIdentificationByIdUseCase(int litigationId) : IUseCase<ViIdentificationDetail>
{
    public int LitigationId { get; } = litigationId;
}

internal sealed class GetIdentificationByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<GetIdentificationByIdUseCase, ViIdentificationDetail>
{
    public async Task<ApiResponse<ViIdentificationDetail>> Handle(GetIdentificationByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViIdentificationDetail>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        ViIdentificationDetail? data = await litigationRepository.GetIdentificationRecordById(useCase.LitigationId, cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.DetailSuccess);
    }
}
