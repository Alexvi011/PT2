// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation.Remedies;

public sealed class GetRemediesUseCase(int litigationId) : IUseCase<List<ViRemedyDetail>>
{
    public int LitigationId { get; } = litigationId;
}

internal sealed class GetRemediesHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory) : IHandler<GetRemediesUseCase, List<ViRemedyDetail>>
{
    public async Task<ApiResponse<List<ViRemedyDetail>>> Handle(GetRemediesUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<List<ViRemedyDetail>>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        List<ViRemedyDetail> data = await litigationRepository.GetRemediesRecords(useCase.LitigationId, cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.ReadSuccess);
    }
}
